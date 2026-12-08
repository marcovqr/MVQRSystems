
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.ConfiguracionesRegionales;

/// <summary>
/// Contiene los datos necesarios para registrar
/// la configuración regional de una instalación.
/// </summary>
public class ConfiguracionRegionalCrearDto
{
    /// <summary>
    /// Nombre del país donde opera la empresa.
    /// Obligatorio. Máximo 100 caracteres.
    /// </summary>
    [Required(ErrorMessage = "El país es obligatorio.")]
    [StringLength(100)]
    public string Pais { get; set; } = string.Empty;

    /// <summary>
    /// Código ISO 3166-1 alfa-2 del país.
    /// Obligatorio. Ejemplos: US, EC.
    /// </summary>
    [Required(ErrorMessage = "El código del país es obligatorio.")]
    [StringLength(2, MinimumLength = 2)]
    public string CodigoPais { get; set; } = string.Empty;

    /// <summary>
    /// Nombre de la moneda utilizada.
    /// Obligatorio. Máximo 50 caracteres.
    /// </summary>
    [Required(ErrorMessage = "La moneda es obligatoria.")]
    [StringLength(50)]
    public string Moneda { get; set; } = string.Empty;

    /// <summary>
    /// Código ISO 4217 de la moneda.
    /// Obligatorio. Ejemplos: USD, EUR.
    /// </summary>
    [Required(ErrorMessage = "El código de moneda es obligatorio.")]
    [StringLength(3, MinimumLength = 3)]
    public string CodigoMoneda { get; set; } = string.Empty;

    /// <summary>
    /// Símbolo utilizado para representar la moneda.
    /// Obligatorio. Ejemplos: $, €, £.
    /// </summary>
    [Required(ErrorMessage = "El símbolo de moneda es obligatorio.")]
    [StringLength(10)]
    public string SimboloMoneda { get; set; } = string.Empty;

    /// <summary>
    /// Código del idioma de la instalación.
    /// Obligatorio. Ejemplos: en, es.
    /// </summary>
    [Required(ErrorMessage = "El idioma es obligatorio.")]
    [StringLength(10)]
    public string Idioma { get; set; } = string.Empty;

    /// <summary>
    /// Formato utilizado para mostrar las fechas.
    /// Obligatorio. Ejemplos: MM/dd/yyyy, dd/MM/yyyy.
    /// </summary>
    [Required(ErrorMessage = "El formato de fecha es obligatorio.")]
    [StringLength(30)]
    public string FormatoFecha { get; set; } = string.Empty;

    /// <summary>
    /// Identificador de la zona horaria.
    /// Obligatorio. Ejemplo: America/New_York.
    /// </summary>
    [Required(ErrorMessage = "La zona horaria es obligatoria.")]
    [StringLength(100)]
    public string ZonaHoraria { get; set; } = string.Empty;

    /// <summary>
    /// Código telefónico internacional del país.
    /// Obligatorio. Ejemplos: +1, +593.
    /// </summary>
    [Required(ErrorMessage = "El código telefónico es obligatorio.")]
    [StringLength(10)]
    public string CodigoTelefonico { get; set; } = string.Empty;

    /// <summary>
    /// Observaciones adicionales.
    /// Opcional. Máximo 1000 caracteres.
    /// </summary>
    [StringLength(1000)]
    public string? Notas { get; set; }
}
