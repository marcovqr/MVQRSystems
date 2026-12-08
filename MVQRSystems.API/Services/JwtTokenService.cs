
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MVQRSystems.API.Configurations;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MVQRSystems.API.Services;

/// <summary>
/// Implementa la generación de tokens JWT
/// para los usuarios autenticados de MVQR Systems.
/// </summary>
public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
    }

    /// <summary>
    /// Genera un token JWT firmado para el usuario.
    /// </summary>
    public string GenerarToken(Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(_settings.Secret))
            throw new InvalidOperationException(
                "No está configurada la clave secreta JWT.");

        if (_settings.ExpirationMinutes <= 0)
            throw new InvalidOperationException(
                "El tiempo de expiración JWT no es válido.");

        // La clave configurada debe ser Base64.
        byte[] keyBytes;

        try
        {
            keyBytes = Convert.FromBase64String(_settings.Secret);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException(
                "La clave secreta JWT no tiene un formato Base64 válido.");
        }

        if (keyBytes.Length < 32)
            throw new InvalidOperationException(
                "La clave JWT debe tener al menos 32 bytes.");

        var securityKey = new SymmetricSecurityKey(keyBytes);

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        // Información que contendrá el token.
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,
                usuario.Id.ToString()),

            new Claim(ClaimTypes.NameIdentifier,
                usuario.Id.ToString()),

            new Claim(ClaimTypes.Name,
                usuario.NombreUsuario),

            new Claim(ClaimTypes.Email,
                usuario.Email),

            new Claim("empresaId",
                usuario.EmpresaId.ToString()),

            new Claim(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        var fechaActual = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: fechaActual,
            expires: fechaActual.AddMinutes(
                _settings.ExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}
