
namespace MVQRSystems.Application.DTOs.Auth;

/// <summary>
/// Datos necesarios para iniciar sesión.
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// Correo electrónico o nombre de usuario.
    /// </summary>
    public string Identificador { get; set; } = string.Empty;

    /// <summary>
    /// Contraseña del usuario.
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
