
using Microsoft.AspNetCore.Identity;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa la protección y verificación de contraseñas
/// utilizando el mecanismo PasswordHasher de ASP.NET Core.
/// </summary>
public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public PasswordService()
    {
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    /// <summary>
    /// Genera un hash seguro de la contraseña.
    /// </summary>
    public string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        return _passwordHasher.HashPassword(
            new Usuario(),
            password);
    }

    /// <summary>
    /// Verifica una contraseña contra su hash almacenado.
    /// </summary>
    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(passwordHash))
        {
            return false;
        }

        var resultado = _passwordHasher.VerifyHashedPassword(
            new Usuario(),
            passwordHash,
            password);

        return resultado == PasswordVerificationResult.Success ||
               resultado == PasswordVerificationResult.SuccessRehashNeeded;
    }
}
