
namespace MVQRSystems.API.Configurations;

/// <summary>
/// Representa la configuración necesaria para generar
/// y validar tokens JWT de MVQR Systems.
/// </summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; }
}
