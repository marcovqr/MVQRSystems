
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVQRSystems.Application.Interfaces;

namespace MVQRSystems.API.Controllers;

/// <summary>
/// Controlador encargado de consultar
/// el catálogo de permisos del sistema.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PermissionsController : ControllerBase
{
    private readonly IPermisoService _permisoService;

    public PermissionsController(IPermisoService permisoService)
    {
        _permisoService = permisoService;
    }

    /// <summary>
    /// Obtiene el catálogo de permisos registrados.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "PERMISOS.CONSULTAR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObtenerPermisos(
        CancellationToken cancellationToken)
    {
        // Consultar los permisos mediante el servicio.
        var permisos = await _permisoService.ObtenerPermisosAsync(
            cancellationToken);

        // Devolver el catálogo al consumidor de la API.
        return Ok(permisos);
    }
}
