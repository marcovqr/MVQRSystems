
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones relacionadas con la autenticación
/// de usuarios en MVQR Systems.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Valida las credenciales del usuario.
    /// Permite iniciar sesión mediante correo o nombre de usuario.
    /// </summary>
    Task<Usuario?> ValidarCredencialesAsync(
        string identificador,
        string password,
        CancellationToken cancellationToken = default);
}
