
using MVQRSystems.Application.DTOs.Permisos;
using MVQRSystems.Application.DTOs.Roles;


namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones disponibles para consultar
/// y administrar los roles de las empresas.
/// </summary>
public interface IRolService
{
    /// <summary>
    /// Obtiene los roles registrados de una empresa.
    /// </summary>
    Task<List<RolDto>> ObtenerRolesPorEmpresaAsync(
        int empresaId,
        CancellationToken cancellationToken = default);
    /// <summary>
    /// Asigna permisos a un rol de una empresa.
    /// </summary>
    Task<bool> AsignarPermisosAsync(
        int rolId,
        int empresaId,
        AsignarPermisosRolRequest request,
        CancellationToken cancellationToken = default);
    /// <summary>
    /// Obtiene los permisos asignados a un rol
    /// de una empresa específica.
    /// </summary>
    Task<List<PermisoDto>> ObtenerPermisosPorRolAsync(
        int rolId,
        int empresaId,
        CancellationToken cancellationToken = default);
    /// <summary>
    /// Crea un nuevo rol para una empresa.
    /// </summary>
    Task<bool> CrearRolAsync(
        int empresaId,
        CrearRolRequest request,
        CancellationToken cancellationToken = default);
    /// <summary>
    /// Actualiza los datos de un rol de una empresa.
    /// </summary>
    Task<bool> ActualizarRolAsync(
        int rolId,
        int empresaId,
        ActualizarRolRequest request,
        CancellationToken cancellationToken = default);
}

