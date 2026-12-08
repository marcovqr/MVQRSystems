
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVQRSystems.Application.DTOs.Usuarios;
using MVQRSystems.Application.Interfaces;
using System.Security.Claims;

namespace MVQRSystems.API.Controllers;

/// <summary>
/// Controlador para consultar la información y los accesos
/// de los usuarios autenticados.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Consulta los roles y permisos del usuario autenticado.
    /// </summary>
    [Authorize(Policy = "USUARIOS.CONSULTAR")] // Solo pueden consultar esta información los usuarios que tengan el permiso USUARIOS.CONSULTAR.
    //[Authorize(Policy = "PERMISO.PRUEBA_SIN_ASIGNAR")] // Permiso temporal para probar el rechazo.
    [HttpGet("mis-accesos")]
    [ProducesResponseType(typeof(UsuarioAccesosDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObtenerMisAccesos(
        CancellationToken cancellationToken)
    {
        // Obtener el identificador del usuario desde el JWT.
        var usuarioIdTexto = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        // Obtener la empresa desde el JWT.
        var empresaIdTexto = User.FindFirst(
            "empresaId")?.Value;

        // Validar los identificadores.
        if (!int.TryParse(usuarioIdTexto, out int usuarioId) ||
            !int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Consultar los accesos del usuario autenticado.
        var accesos = await _userService.ObtenerAccesosUsuarioAsync(
            usuarioId,
            empresaId,
            cancellationToken);

        if (accesos == null)
        {
            return NotFound(new
            {
                mensaje = "No se encontró el usuario o está inactivo."
            });
        }

        return Ok(accesos);
    }

    /// <summary>
    /// Asigna o actualiza los roles de un usuario.
    /// </summary>
    [HttpPut("{usuarioId:int}/roles")]
    [Authorize(Policy = "ROLES.GESTIONAR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AsignarRoles(
        int usuarioId,
        [FromBody] AsignarRolesUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        // Obtener la empresa desde el token JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Validar que la lista de roles no sea nula.
        // Se permite una lista vacía para retirar todos los roles.
        if (request.RolIds == null)
        {
            return BadRequest(new
            {
                mensaje = "La lista de roles es obligatoria."
            });
        }

        // Rechazar identificadores iguales o menores que cero.
        if (request.RolIds.Any(id => id <= 0))
        {
            return BadRequest(new
            {
                mensaje = "Los identificadores de roles deben ser mayores que cero."
            });
        }

        // Ejecutar la asignación mediante el servicio.
        var resultado = await _userService.AsignarRolesAsync(
            usuarioId,
            empresaId,
            request,
            cancellationToken);

        if (!resultado)
        {
            return BadRequest(new
            {
                mensaje = "El usuario no existe o uno o más roles no están disponibles."
            });
        }

        // Diferenciar el retiro completo de roles.
        if (request.RolIds.Count == 0)
        {
            return Ok(new
            {
                mensaje = "Se retiraron todos los roles del usuario correctamente."
            });
        }

        return Ok(new
        {
            mensaje = "Los roles del usuario se actualizaron correctamente."
        });
    }


    /// <summary>
    /// Crea un nuevo usuario dentro de la empresa
    /// del administrador autenticado.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "USUARIOS.CREAR")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CrearUsuario(
        [FromBody] CrearUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        // Obtener la empresa desde el token JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Crear el usuario dentro de la empresa autenticada.
        var resultado = await _userService.CrearUsuarioAsync(
            empresaId,
            request,
            cancellationToken);

        if (!resultado)
        {
            return BadRequest(new
            {
                mensaje = "No se pudo crear el usuario. Verifica los datos o comprueba si el nombre de usuario o correo ya existen."
            });
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            mensaje = "El usuario se creó correctamente."
        });
    }


    /// <summary>
    /// Consulta todos los usuarios de la empresa
    /// del administrador autenticado.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "USUARIOS.CONSULTAR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObtenerUsuarios(
        CancellationToken cancellationToken)
    {
        // Obtener la empresa desde el token JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Consultar los usuarios de la empresa autenticada.
        var usuarios = await _userService.ObtenerUsuariosPorEmpresaAsync(
            empresaId,
            cancellationToken);

        return Ok(usuarios);
    }

    /// <summary>
    /// Actualiza los datos de un usuario de la empresa.
    /// </summary>
    [HttpPut("{usuarioId:int}")]
    [Authorize(Policy = "USUARIOS.EDITAR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ActualizarUsuario(
        int usuarioId,
        [FromBody] ActualizarUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        // Obtener la empresa desde el token JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Ejecutar la actualización del usuario.
        var resultado = await _userService.ActualizarUsuarioAsync(
            usuarioId,
            empresaId,
            request,
            cancellationToken);

        if (!resultado)
        {
            return BadRequest(new
            {
                mensaje = "No se pudo actualizar el usuario. Verifica los datos o comprueba si el nombre de usuario o correo ya existen."
            });
        }

        return Ok(new
        {
            mensaje = "El usuario se actualizó correctamente."
        });
    }


    /// <summary>
    /// Restablece la contraseña de un usuario de la empresa.
    /// </summary>
    [HttpPut("{usuarioId:int}/password")]
    [Authorize(Policy = "USUARIOS.EDITAR")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CambiarPasswordUsuario(
        int usuarioId,
        [FromBody] CambiarPasswordUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        // Obtener la empresa desde el token JWT.
        var empresaIdTexto = User.FindFirst("empresaId")?.Value;

        if (!int.TryParse(empresaIdTexto, out int empresaId))
        {
            return Unauthorized();
        }

        // Ejecutar el cambio de contraseña.
        var resultado = await _userService.CambiarPasswordUsuarioAsync(
            usuarioId,
            empresaId,
            request,
            cancellationToken);

        if (!resultado)
        {
            return BadRequest(new
            {
                mensaje = "No se pudo cambiar la contraseña. Verifica los datos del usuario."
            });
        }

        return Ok(new
        {
            mensaje = "La contraseña se actualizó correctamente."
        });
    }

}
