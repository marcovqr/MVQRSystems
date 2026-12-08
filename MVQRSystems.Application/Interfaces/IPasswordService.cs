
namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones para proteger y verificar contraseñas.
/// </summary>
public interface IPasswordService
{
    /// <summary>
    /// Genera un hash seguro de la contraseña.
    /// </summary>
    string HashPassword(string password);

    /// <summary>
    /// Verifica si una contraseña coincide con su hash.
    /// </summary>
    bool VerifyPassword(string password, string passwordHash);
}
