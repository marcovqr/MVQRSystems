
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.Permisos;
using MVQRSystems.Application.DTOs.Roles;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Infrastructure.Persistence;


namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa las operaciones de consulta
/// de los roles registrados por empresa.
/// </summary>
public class RolService : IRolService
{
    private readonly ApplicationDbContext _context;

    public RolService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtiene los roles activos de una empresa específica.
    /// </summary>
    public async Task<List<RolDto>> ObtenerRolesPorEmpresaAsync(
        int empresaId,
        CancellationToken cancellationToken = default)
    {
        // Consultar únicamente los roles pertenecientes
        // a la empresa indicada.
        var roles = await _context.Roles
            .AsNoTracking()
            .Where(r => r.EmpresaId == empresaId)
            .OrderBy(r => r.Nombre)
            .Select(r => new RolDto
            {
                Id = r.Id,
                EmpresaId = r.EmpresaId,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion,
                Estado = r.Estado
            })
            .ToListAsync(cancellationToken);

        return roles;
    }


    /// <summary>
    /// Actualiza los permisos asignados a un rol.
    /// Conserva los seleccionados y retira los desmarcados.
    /// </summary>
    public async Task<bool> AsignarPermisosAsync(
        int rolId,
        int empresaId,
        AsignarPermisosRolRequest request,
        CancellationToken cancellationToken = default)
    {
        // Buscar el rol y comprobar que pertenece a la empresa.
        var rol = await _context.Roles
            .FirstOrDefaultAsync(
                r => r.Id == rolId && r.EmpresaId == empresaId,
                cancellationToken);

        if (rol == null)
            return false;

        // Eliminar identificadores repetidos.
        var permisoIds = request.PermisoIds
            .Distinct()
            .ToList();

        // Validar que todos los permisos existan y estén activos.
        var permisosExistentes = await _context.Permisos
            .Where(p => permisoIds.Contains(p.Id) && p.Estado)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        if (permisosExistentes.Count != permisoIds.Count)
            return false;

        // Iniciar una transacción para garantizar
        // que todos los cambios se guarden correctamente.
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        // Obtener las asignaciones actuales del rol.
        var asignacionesActuales = await _context.RolPermisos
            .Where(rp => rp.RolId == rolId)
            .ToListAsync(cancellationToken);

        // Identificar los permisos que deben retirarse.
        var permisosRetirar = asignacionesActuales
            .Where(rp => !permisoIds.Contains(rp.PermisoId))
            .ToList();

        // Identificar los permisos nuevos que deben agregarse.
        var permisosAgregar = permisoIds
            .Except(asignacionesActuales.Select(rp => rp.PermisoId))
            .ToList();

        // Retirar las asignaciones desmarcadas.
        _context.RolPermisos.RemoveRange(permisosRetirar);

        // Agregar las nuevas asignaciones.
        foreach (var permisoId in permisosAgregar)
        {
            _context.RolPermisos.Add(new Domain.Entities.RolPermiso
            {
                RolId = rolId,
                PermisoId = permisoId,
                FechaAsignacion = DateTime.UtcNow
            });
        }

        // Guardar los cambios en SQL Server.
        await _context.SaveChangesAsync(cancellationToken);

        // Confirmar la transacción.
        await transaction.CommitAsync(cancellationToken);

        return true;
    }


    /// <summary>
    /// Obtiene los permisos asignados a un rol
    /// de una empresa específica.
    /// </summary>
    public async Task<List<PermisoDto>> ObtenerPermisosPorRolAsync(
        int rolId,
        int empresaId,
        CancellationToken cancellationToken = default)
    {
        // Consultar los permisos asociados al rol,
        // verificando que el rol pertenezca a la empresa.
        var permisos = await _context.RolPermisos
            .AsNoTracking()
            .Where(rp =>
                rp.RolId == rolId &&
                rp.Rol.EmpresaId == empresaId)
            .Select(rp => new PermisoDto
            {
                Id = rp.Permiso.Id,
                Codigo = rp.Permiso.Codigo,
                Nombre = rp.Permiso.Nombre,
                Modulo = rp.Permiso.Modulo,
                Estado = rp.Permiso.Estado
            })
            .OrderBy(p => p.Modulo)
            .ThenBy(p => p.Nombre)
            .ToListAsync(cancellationToken);

        return permisos;
    }


    /// <summary>
    /// Crea un nuevo rol para una empresa.
    /// </summary>
    public async Task<bool> CrearRolAsync(
        int empresaId,
        CrearRolRequest request,
        CancellationToken cancellationToken = default)
    {
        // Limpiar espacios al inicio y al final del nombre.
        var nombre = request.Nombre.Trim();

        // Evitar nombres vacíos.
        if (string.IsNullOrWhiteSpace(nombre))
            return false;

        // Verificar que no exista otro rol con el mismo nombre
        // dentro de la empresa.
        var existeRol = await _context.Roles
            .AnyAsync(
                r => r.EmpresaId == empresaId &&
                     r.Nombre.ToLower() == nombre.ToLower(),
                cancellationToken);

        if (existeRol)
            return false;

        // Crear el nuevo rol.
        var rol = new Domain.Entities.Rol
        {
            EmpresaId = empresaId,
            Nombre = nombre,
            Descripcion = request.Descripcion?.Trim(),
            Notas = request.Notas?.Trim(),
            Estado = true,
            FechaCreacion = DateTime.UtcNow
        };

        // Guardar el rol en SQL Server.
        _context.Roles.Add(rol);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }


    /// <summary>
    /// Actualiza los datos de un rol de una empresa.
    /// </summary>
    public async Task<bool> ActualizarRolAsync(
        int rolId,
        int empresaId,
        ActualizarRolRequest request,
        CancellationToken cancellationToken = default)
    {
        // Buscar el rol y comprobar que pertenece a la empresa.
        var rol = await _context.Roles
            .FirstOrDefaultAsync(
                r => r.Id == rolId && r.EmpresaId == empresaId,
                cancellationToken);

        // Si el rol no existe, no se puede actualizar.
        if (rol == null)
            return false;

        // Limpiar espacios del nombre.
        var nombre = request.Nombre.Trim();

        // Evitar nombres vacíos.
        if (string.IsNullOrWhiteSpace(nombre))
            return false;

        // Comprobar que el nombre no esté utilizado
        // por otro rol de la misma empresa.
        var nombreExiste = await _context.Roles
            .AnyAsync(
                r => r.EmpresaId == empresaId &&
                     r.Id != rolId &&
                     r.Nombre.ToLower() == nombre.ToLower(),
                cancellationToken);

        if (nombreExiste)
            return false;

        // Actualizar los datos del rol.
        rol.Nombre = nombre;
        rol.Descripcion = request.Descripcion?.Trim();
        rol.Notas = request.Notas?.Trim();
        rol.Estado = request.Estado;

        // Guardar los cambios en SQL Server.
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }


}
