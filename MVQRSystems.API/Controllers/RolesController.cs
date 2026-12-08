
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Application.DTOs.Roles;

namespace MVQRSystems.API.Controllers;

/// <summary>
/// Controlador encargado de consultar
/// los roles de la empresa del usuario autenticado.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRolService _rolService;

    public RolesController(IRolService rolService)
    {
        _rolService = rolService;
    }

    /// <summary>
    /// Obtiene los roles de la empresa del usuario autenticado.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "ROLES.CONSULTAR")]
    [ProducesResponseType(typeof(List<RolDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObtenerRoles(
        CancellationToken cancellationToken)
    {
        // Obtener el identificador de empresa desde el JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        // Validar que el identificador sea correcto.
        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Consultar únicamente los roles de la empresa autenticada.
        var roles = await _rolService.ObtenerRolesPorEmpresaAsync(
            empresaId,
            cancellationToken);

        return Ok(roles);
    }


    /// <summary>
    /// Asigna, actualiza o retira permisos de un rol.
    /// </summary>
    [HttpPut("{rolId:int}/permisos")]
    [Authorize(Policy = "ROLES.GESTIONAR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AsignarPermisos(
        int rolId,
        [FromBody] AsignarPermisosRolRequest request,
        CancellationToken cancellationToken)
    {
        // Obtener la empresa desde el token JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Validar que la lista de permisos no sea nula.
        // Se permite una lista vacía para retirar todos los permisos.
        if (request.PermisoIds == null)
        {
            return BadRequest(new
            {
                mensaje = "La lista de permisos es obligatoria."
            });
        }

        // Rechazar identificadores iguales o menores que cero.
        if (request.PermisoIds.Any(id => id <= 0))
        {
            return BadRequest(new
            {
                mensaje = "Los identificadores de permisos deben ser mayores que cero."
            });
        }

        // Ejecutar la actualización mediante el servicio.
        var resultado = await _rolService.AsignarPermisosAsync(
            rolId,
            empresaId,
            request,
            cancellationToken);

        if (!resultado)
        {
            return BadRequest(new
            {
                mensaje = "El rol no existe o uno o más permisos no están disponibles."
            });
        }

        // Diferenciar si se retiraron todos los permisos
        // o si se asignaron/actualizaron permisos.
        if (request.PermisoIds.Count == 0)
        {
            return Ok(new
            {
                mensaje = "Se retiraron todos los permisos del rol correctamente."
            });
        }

        return Ok(new
        {
            mensaje = "Los permisos del rol se actualizaron correctamente."
        });
    }

    /// <summary>
    /// Consulta los permisos asignados a un rol.
    /// </summary>
    [HttpGet("{rolId:int}/permisos")]
    [Authorize(Policy = "ROLES.CONSULTAR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObtenerPermisosPorRol(
        int rolId,
        CancellationToken cancellationToken)
    {
        // Obtener la empresa desde el token JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Consultar los permisos asignados al rol
        // dentro de la empresa autenticada.
        var permisos = await _rolService.ObtenerPermisosPorRolAsync(
            rolId,
            empresaId,
            cancellationToken);

        return Ok(permisos);
    }


    /// <summary>
    /// Crea un nuevo rol para la empresa autenticada.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "ROLES.GESTIONAR")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CrearRol(
        [FromBody] CrearRolRequest request,
        CancellationToken cancellationToken)
    {
        // Obtener la empresa desde el token JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Ejecutar la creación del rol.
        var resultado = await _rolService.CrearRolAsync(
            empresaId,
            request,
            cancellationToken);

        // Verificar si el rol pudo crearse.
        if (!resultado)
        {
            return BadRequest(new
            {
                mensaje = "No fue posible crear el rol. Verifique que el nombre no esté repetido."
            });
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            mensaje = "El rol se creó correctamente."
        });
    }

    /// <summary>
    /// Actualiza los datos de un rol de la empresa autenticada.
    /// </summary>
    [HttpPut("{rolId:int}")]
    [Authorize(Policy = "ROLES.GESTIONAR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActualizarRol(
        int rolId,
        [FromBody] ActualizarRolRequest request,
        CancellationToken cancellationToken)
    {
        // Obtener la empresa desde el token JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Ejecutar la actualización mediante el servicio.
        var resultado = await _rolService.ActualizarRolAsync(
            rolId,
            empresaId,
            request,
            cancellationToken);

        if (!resultado)
        {
            return BadRequest(new
            {
                mensaje = "No fue posible actualizar el rol. Verifique que exista y que el nombre no esté repetido."
            });
        }

        return Ok(new
        {
            mensaje = "El rol se actualizó correctamente."
        });
    }

}
