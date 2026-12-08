
namespace MVQRSystems.Application.DTOs.Auth;

/// <summary>
/// Respuesta generada después de una autenticación exitosa.
/// </summary>
public class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public DateTime ExpiresAt { get; set; }

    public int UsuarioId { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string NombreUsuario { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int EmpresaId { get; set; }

    public string NombreEmpresa { get; set; } = string.Empty;
}
