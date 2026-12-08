
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa la configuración regional de una instalación de MVQR Systems.
/// Define el país, moneda, idioma, formato de fecha y zona horaria
/// utilizados por la empresa.
/// Cada empresa tendrá una única configuración regional.
/// </summary>
public class ConfiguracionRegional
{
    /// <summary>
    /// Identificador único de la configuración regional.
    /// Es obligatorio y se genera automáticamente en la base de datos.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador de la empresa a la que pertenece esta configuración.
    /// Es obligatorio y establece la relación uno a uno con Empresa.
    /// </summary>
    [Required]
    public int EmpresaId { get; set; }

    /// <summary>
    /// Nombre del país donde opera la empresa.
    /// Es obligatorio y admite hasta 100 caracteres.
    /// </summary>
    [Required(ErrorMessage = "El país es obligatorio.")]
    [StringLength(100)]
    public string Pais { get; set; } = string.Empty;

    /// <summary>
    /// Código ISO 3166-1 alfa-2 del país.
    /// Es obligatorio y admite exactamente dos caracteres.
    /// Ejemplos: US, EC.
    /// </summary>
    [Required(ErrorMessage = "El código del país es obligatorio.")]
    [StringLength(2, MinimumLength = 2)]
    public string CodigoPais { get; set; } = string.Empty;

    /// <summary>
    /// Nombre de la moneda utilizada por la empresa.
    /// Es obligatorio y admite hasta 50 caracteres.
    /// </summary>
    [Required(ErrorMessage = "La moneda es obligatoria.")]
    [StringLength(50)]
    public string Moneda { get; set; } = string.Empty;

    /// <summary>
    /// Código ISO 4217 de la moneda.
    /// Es obligatorio y admite exactamente tres caracteres.
    /// Ejemplos: USD, EUR.
    /// </summary>
    [Required(ErrorMessage = "El código de moneda es obligatorio.")]
    [StringLength(3, MinimumLength = 3)]
    public string CodigoMoneda { get; set; } = string.Empty;

    /// <summary>
    /// Símbolo utilizado para representar la moneda.
    /// Es obligatorio y admite hasta 10 caracteres.
    /// Ejemplos: $, €, £.
    /// </summary>
    [Required(ErrorMessage = "El símbolo de moneda es obligatorio.")]
    [StringLength(10)]
    public string SimboloMoneda { get; set; } = string.Empty;

    /// <summary>
    /// Código del idioma utilizado por la instalación.
    /// Es obligatorio y admite hasta 10 caracteres.
    /// Ejemplos: en, es.
    /// </summary>
    [Required(ErrorMessage = "El idioma es obligatorio.")]
    [StringLength(10)]
    public string Idioma { get; set; } = string.Empty;

    /// <summary>
    /// Formato utilizado para mostrar las fechas.
    /// Es obligatorio y admite hasta 30 caracteres.
    /// Ejemplos: MM/dd/yyyy, dd/MM/yyyy.
    /// </summary>
    [Required(ErrorMessage = "El formato de fecha es obligatorio.")]
    [StringLength(30)]
    public string FormatoFecha { get; set; } = string.Empty;

    /// <summary>
    /// Identificador de la zona horaria utilizada por la instalación.
    /// Es obligatorio y admite hasta 100 caracteres.
    /// Ejemplo: America/New_York.
    /// </summary>
    [Required(ErrorMessage = "La zona horaria es obligatoria.")]
    [StringLength(100)]
    public string ZonaHoraria { get; set; } = string.Empty;

    /// <summary>
    /// Código telefónico internacional del país.
    /// Es obligatorio y admite hasta 10 caracteres.
    /// Ejemplos: +1, +593.
    /// </summary>
    [Required(ErrorMessage = "El código telefónico es obligatorio.")]
    [StringLength(10)]
    public string CodigoTelefonico { get; set; } = string.Empty;

    /// <summary>
    /// Observaciones o información adicional de la configuración regional.
    /// Es opcional y admite hasta 1000 caracteres.
    /// </summary>
    [StringLength(1000)]
    public string? Notas { get; set; }

    /// <summary>
    /// Referencia a la empresa propietaria de esta configuración regional.
    /// </summary>
    public Empresa Empresa { get; set; } = null!;
}
