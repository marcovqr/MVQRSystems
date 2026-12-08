
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.Usuarios;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Persistence;

namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa las operaciones de administración de usuarios.
/// </summary>
public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordService _passwordService;

    public UserService(
        ApplicationDbContext context,
        IPasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    /// <summary>
    /// Registra un nuevo usuario asociado a una empresa.
    /// </summary>

    public async Task<bool> CrearUsuarioAsync(
        int empresaId,
        CrearUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validar los datos obligatorios.
        if (empresaId <= 0 ||
            string.IsNullOrWhiteSpace(request.Nombre) ||
            string.IsNullOrWhiteSpace(request.NombreUsuario) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return false;
        }

        // Normalizar los datos.
        var nombre = request.Nombre.Trim();
        var nombreUsuario = request.NombreUsuario.Trim().ToLowerInvariant();
        var email = request.Email.Trim().ToLowerInvariant();

        // Validar longitudes.
        if (nombre.Length > 150 ||
            nombreUsuario.Length > 50 ||
            email.Length > 254)
        {
            return false;
        }

        // Verificar que la empresa exista y esté activa.
        var empresaActiva = await _context.Empresas
            .AnyAsync(e =>
                e.Id == empresaId &&
                e.Estado,
                cancellationToken);

        if (!empresaActiva)
            return false;

        // Verificar que el nombre de usuario no esté registrado.
        var nombreUsuarioExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.EmpresaId == empresaId &&
                u.NombreUsuario == nombreUsuario,
                cancellationToken);

        if (nombreUsuarioExiste)
            return false;

        // Verificar que el correo no esté registrado.
        var emailExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.EmpresaId == empresaId &&
                u.Email == email,
                cancellationToken);

        if (emailExiste)
            return false;

        // Generar el hash seguro de la contraseña.
        var passwordHash = _passwordService.HashPassword(
            request.Password);

        // Construir la entidad Usuario.
        var usuario = new Usuario
        {
            EmpresaId = empresaId,
            Nombre = nombre,
            NombreUsuario = nombreUsuario,
            Email = email,
            PasswordHash = passwordHash,
            Estado = true,
            FechaCreacion = DateTime.UtcNow
        };

        // Guardar el usuario en SQL Server.
        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }


    /// <summary>
    /// Consulta los datos, roles y permisos de un usuario.
    /// Solo devuelve información si el usuario pertenece
    /// a la empresa indicada y está activo.
    /// </summary>
    public async Task<UsuarioAccesosDto?> ObtenerAccesosUsuarioAsync(
        int usuarioId,
        int empresaId,
        CancellationToken cancellationToken = default)
    {
        // Consultar el usuario dentro de la empresa correspondiente.
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .Where(u =>
                u.Id == usuarioId &&
                u.EmpresaId == empresaId &&
                u.Estado)
            .Select(u => new UsuarioAccesosDto
            {
                // Datos básicos del usuario.
                Id = u.Id,
                EmpresaId = u.EmpresaId,
                Nombre = u.Nombre,
                NombreUsuario = u.NombreUsuario,
                Email = u.Email,

                // Obtener los nombres de sus roles activos.
                Roles = u.UsuariosRoles
                    .Where(ur => ur.Rol.Estado)
                    .Select(ur => ur.Rol.Nombre)
                    .ToList(),

                // Obtener los códigos de los permisos activos.
                // Se consideran los permisos de todos sus roles.
                Permisos = u.UsuariosRoles
                    .Where(ur => ur.Rol.Estado)
                    .SelectMany(ur => ur.Rol.RolesPermisos)
                    .Where(rp => rp.Permiso.Estado)
                    .Select(rp => rp.Permiso.Codigo)
                    .Distinct()
                    .ToList()
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Si el usuario no existe, no está activo
        // o pertenece a otra empresa, devuelve null.
        return usuario;
    }


    /// <summary>
    /// Asigna o actualiza los roles de un usuario.
    /// </summary>
    public async Task<bool> AsignarRolesAsync(
        int usuarioId,
        int empresaId,
        AsignarRolesUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        // Buscar el usuario y comprobar que pertenece a la empresa.
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(
                u => u.Id == usuarioId && u.EmpresaId == empresaId,
                cancellationToken);

        if (usuario == null)
            return false;

        // Eliminar identificadores repetidos.
        var rolIds = request.RolIds
            .Distinct()
            .ToList();

        // Comprobar que todos los roles existan,
        // pertenezcan a la empresa y estén activos.
        var rolesExistentes = await _context.Roles
            .Where(r =>
                rolIds.Contains(r.Id) &&
                r.EmpresaId == empresaId &&
                r.Estado)
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);

        // Rechazar si algún rol no existe o está inactivo.
        if (rolesExistentes.Count != rolIds.Count)
            return false;

        // Iniciar una transacción para proteger la actualización.
        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        // Obtener las asignaciones actuales del usuario.
        var asignacionesActuales = await _context.UsuarioRoles
            .Where(ur =>
                ur.UsuarioId == usuarioId &&
                ur.EmpresaId == empresaId)
            .ToListAsync(cancellationToken);

        // Identificar los roles que deben retirarse.
        var rolesRetirar = asignacionesActuales
            .Where(ur => !rolIds.Contains(ur.RolId))
            .ToList();

        // Identificar los roles nuevos.
        var rolesAgregar = rolIds
            .Except(asignacionesActuales.Select(ur => ur.RolId))
            .ToList();

        // Retirar las asignaciones que ya no corresponden.
        _context.UsuarioRoles.RemoveRange(rolesRetirar);

        // Crear las nuevas asignaciones.
        foreach (var rolId in rolesAgregar)
        {
            _context.UsuarioRoles.Add(new Domain.Entities.UsuarioRol
            {
                UsuarioId = usuarioId,
                EmpresaId = empresaId,
                RolId = rolId,
                FechaAsignacion = DateTime.UtcNow
            });
        }

        // Guardar los cambios.
        await _context.SaveChangesAsync(cancellationToken);

        // Confirmar la transacción.
        await transaction.CommitAsync(cancellationToken);

        return true;
    }


    /// <summary>
    /// Obtiene todos los usuarios de una empresa,
    /// incluyendo los roles asignados a cada uno.
    /// </summary>
    public async Task<List<UsuarioListaDto>> ObtenerUsuariosPorEmpresaAsync(
        int empresaId,
        CancellationToken cancellationToken = default)
    {
        // Consultar los usuarios que pertenecen a la empresa.
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Where(u => u.EmpresaId == empresaId)
            .OrderBy(u => u.Nombre)
            .Select(u => new UsuarioListaDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                NombreUsuario = u.NombreUsuario,
                Email = u.Email,
                Estado = u.Estado,
                FechaCreacion = u.FechaCreacion,

                // Obtener los nombres de los roles asignados.
                Roles = u.UsuariosRoles
                    .Where(ur => ur.Rol.Estado)
                    .Select(ur => ur.Rol.Nombre)
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        return usuarios;
    }

    /// <summary>
    /// Actualiza los datos de un usuario perteneciente a una empresa.
    /// </summary>
    public async Task<bool> ActualizarUsuarioAsync(
        int usuarioId,
        int empresaId,
        ActualizarUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validar los datos obligatorios.
        if (usuarioId <= 0 ||
            empresaId <= 0 ||
            string.IsNullOrWhiteSpace(request.Nombre) ||
            string.IsNullOrWhiteSpace(request.NombreUsuario) ||
            string.IsNullOrWhiteSpace(request.Email))
        {
            return false;
        }

        // Normalizar los datos.
        var nombre = request.Nombre.Trim();
        var nombreUsuario = request.NombreUsuario.Trim().ToLowerInvariant();
        var email = request.Email.Trim().ToLowerInvariant();

        // Validar longitudes.
        if (nombre.Length > 150 ||
            nombreUsuario.Length > 50 ||
            email.Length > 254)
        {
            return false;
        }

        // Buscar el usuario dentro de la empresa autenticada.
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.Id == usuarioId &&
                u.EmpresaId == empresaId,
                cancellationToken);

        if (usuario == null)
        {
            return false;
        }

        // Comprobar que el nombre de usuario no pertenezca
        // a otro usuario de la misma empresa.
        var nombreUsuarioExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.EmpresaId == empresaId &&
                u.NombreUsuario == nombreUsuario &&
                u.Id != usuarioId,
                cancellationToken);

        if (nombreUsuarioExiste)
        {
            return false;
        }

        // Comprobar que el correo no pertenezca
        // a otro usuario de la misma empresa.
        var emailExiste = await _context.Usuarios
            .AnyAsync(u =>
                u.EmpresaId == empresaId &&
                u.Email == email &&
                u.Id != usuarioId,
                cancellationToken);

        if (emailExiste)
        {
            return false;
        }

        // Actualizar los datos del usuario.
        usuario.Nombre = nombre;
        usuario.NombreUsuario = nombreUsuario;
        usuario.Email = email;
        usuario.Estado = request.Estado;

        // Guardar los cambios en SQL Server.
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }


    /// <summary>
    /// Cambia la contraseña de un usuario perteneciente a una empresa.
    /// </summary>
    public async Task<bool> CambiarPasswordUsuarioAsync(
        int usuarioId,
        int empresaId,
        CambiarPasswordUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validar los identificadores y la nueva contraseña.
        if (usuarioId <= 0 ||
            empresaId <= 0 ||
            string.IsNullOrWhiteSpace(request.NuevaPassword))
        {
            return false;
        }

        // Validar la longitud de la contraseña.
        if (request.NuevaPassword.Length < 8 ||
            request.NuevaPassword.Length > 100)
        {
            return false;
        }

        // Buscar el usuario dentro de la empresa correspondiente.
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.Id == usuarioId &&
                u.EmpresaId == empresaId,
                cancellationToken);

        if (usuario == null)
        {
            return false;
        }

        // Generar el hash seguro de la nueva contraseña.
        var passwordHash = _passwordService.HashPassword(
            request.NuevaPassword);

        // Actualizar la contraseña del usuario.
        usuario.PasswordHash = passwordHash;

        // Guardar los cambios en SQL Server.
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

}
