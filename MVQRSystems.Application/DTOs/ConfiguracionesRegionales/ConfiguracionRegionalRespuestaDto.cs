

namespace MVQRSystems.Application.DTOs.ConfiguracionesRegionales;

/// <summary>
/// Contiene la configuración regional de una empresa
/// para devolverla desde la API al frontend.
/// </summary>
public class ConfiguracionRegionalRespuestaDto
{
    /// <summary>
    /// Identificador de la configuración regional.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// País donde opera la empresa.
    /// </summary>
    public string Pais { get; set; } = string.Empty;

    /// <summary>
    /// Código ISO del país.
    /// </summary>
    public string CodigoPais { get; set; } = string.Empty;

    /// <summary>
    /// Nombre de la moneda.
    /// </summary>
    public string Moneda { get; set; } = string.Empty;

    /// <summary>
    /// Código ISO de la moneda.
    /// </summary>
    public string CodigoMoneda { get; set; } = string.Empty;

    /// <summary>
    /// Símbolo de la moneda.
    /// </summary>
    public string SimboloMoneda { get; set; } = string.Empty;

    /// <summary>
    /// Idioma de la instalación.
    /// </summary>
    public string Idioma { get; set; } = string.Empty;

    /// <summary>
    /// Formato de fecha utilizado.
    /// </summary>
    public string FormatoFecha { get; set; } = string.Empty;

    /// <summary>
    /// Zona horaria de la instalación.
    /// </summary>
    public string ZonaHoraria { get; set; } = string.Empty;

    /// <summary>
    /// Código telefónico internacional.
    /// </summary>
    public string CodigoTelefonico { get; set; } = string.Empty;

    /// <summary>
    /// Observaciones adicionales.
    /// </summary>
    public string? Notas { get; set; }
}
