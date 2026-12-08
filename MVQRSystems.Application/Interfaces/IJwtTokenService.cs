
namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones para generar tokens
/// de autenticación JWT.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>
    /// Genera un token JWT para un usuario autenticado.
    /// </summary>
    string GenerarToken(
        MVQRSystems.Domain.Entities.Usuario usuario);
}
