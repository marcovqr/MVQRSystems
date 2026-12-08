
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Persistence;

namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa la validación de credenciales de los usuarios.
/// </summary>
public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordService _passwordService;

    public AuthService(
        ApplicationDbContext context,
        IPasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    /// <summary>
    /// Valida las credenciales mediante correo o nombre de usuario.
    /// Comprueba también el estado del usuario y de su empresa.
    /// </summary>
    public async Task<Usuario?> ValidarCredencialesAsync(
        string identificador,
        string password,
        CancellationToken cancellationToken = default)
    {
        // Validar los datos recibidos.
        if (string.IsNullOrWhiteSpace(identificador) ||
            string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        // Normalizar el identificador.
        identificador = identificador.Trim().ToLowerInvariant();

        // Buscar el usuario y su empresa.
        var usuarios = await _context.Usuarios
            .AsNoTracking()
            .Include(u => u.Empresa)
            .Where(u =>
                u.Email == identificador ||
                u.NombreUsuario == identificador)
            .Take(2)
            .ToListAsync(cancellationToken);

        // Evitar resultados ambiguos.
        if (usuarios.Count != 1)
        {
            return null;
        }

        var usuario = usuarios[0];

        // Verificar que el usuario esté activo.
        if (!usuario.Estado)
        {
            return null;
        }

        // Verificar que la empresa esté activa.
        if (!usuario.Empresa.Estado)
        {
            return null;
        }

        // Verificar la contraseña.
        var passwordValida = _passwordService.VerifyPassword(
            password,
            usuario.PasswordHash);

        if (!passwordValida)
        {
            return null;
        }

        return usuario;
    }
}
