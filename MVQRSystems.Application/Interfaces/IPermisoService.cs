
using MVQRSystems.Application.DTOs.Permisos;

namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones disponibles para consultar
/// y administrar el catálogo de permisos.
/// </summary>
public interface IPermisoService
{
    /// <summary>
    /// Obtiene todos los permisos registrados en el sistema.
    /// </summary>
    Task<List<PermisoDto>> ObtenerPermisosAsync(
        CancellationToken cancellationToken = default);
}
