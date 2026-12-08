
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MVQRSystems.API.Configurations;
using MVQRSystems.Application.DTOs.Auth;
using MVQRSystems.Application.Interfaces;

namespace MVQRSystems.API.Controllers;

/// <summary>
/// Controlador responsable de la autenticación
/// de usuarios de MVQR Systems.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtSettings _jwtSettings;

    public AuthController(
        IAuthService authService,
        IJwtTokenService jwtTokenService,
        IOptions<JwtSettings> jwtOptions)
    {
        _authService = authService;
        _jwtTokenService = jwtTokenService;
        _jwtSettings = jwtOptions.Value;
    }

    /// <summary>
    /// Inicia sesión mediante correo o nombre de usuario.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        // Validar los datos recibidos.
        if (string.IsNullOrWhiteSpace(request.Identificador) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                mensaje = "Debe ingresar usuario y contraseña."
            });
        }

        // Validar las credenciales.
        var usuario = await _authService.ValidarCredencialesAsync(
            request.Identificador,
            request.Password,
            cancellationToken);

        // No revelar si falló el usuario o la contraseña.
        if (usuario is null)
        {
            return Unauthorized(new
            {
                mensaje = "Credenciales incorrectas o usuario inactivo."
            });
        }

        // Generar el token JWT.
        var token = _jwtTokenService.GenerarToken(usuario);

        // Calcular la fecha de expiración.
        var fechaExpiracion = DateTime.UtcNow.AddMinutes(
            _jwtSettings.ExpirationMinutes);

        // Construir la respuesta.
        var response = new LoginResponse
        {
            AccessToken = token,
            TokenType = "Bearer",
            ExpiresAt = fechaExpiracion,
            UsuarioId = usuario.Id,
            Nombre = usuario.Nombre,
            NombreUsuario = usuario.NombreUsuario,
            Email = usuario.Email,
            EmpresaId = usuario.EmpresaId,
            NombreEmpresa = usuario.Empresa.NombreComercial
        };

        return Ok(response);
    }
}
