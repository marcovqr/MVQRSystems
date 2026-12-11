
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa una cotización comercial generada por una empresa.
/// Conserva una copia histórica de los datos de la empresa y del cliente.
/// </summary>
public class Cotizacion
{
    #region Identificación

    /// <summary>
    /// Identificador único de la cotización.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Empresa propietaria de la cotización.
    /// </summary>
    public int EmpresaId { get; set; }

    /// <summary>
    /// Cliente al que se dirige la cotización.
    /// </summary>
    public int ClienteId { get; set; }

    /// <summary>
    /// Número único de cotización dentro de la empresa.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Numero { get; set; } = string.Empty;

    /// <summary>
    /// Estado actual de la cotización.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Estado { get; set; } = "Borrador";

    #endregion

    #region Datos históricos de la empresa

    /// <summary>
    /// Nombre o razón social de la empresa al emitir la cotización.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string EmpresaNombre { get; set; } = string.Empty;

    /// <summary>
    /// RUC de la empresa al emitir la cotización.
    /// </summary>
    [MaxLength(20)]
    public string? EmpresaRuc { get; set; }

    /// <summary>
    /// Dirección de la empresa al emitir la cotización.
    /// </summary>
    [MaxLength(300)]
    public string? EmpresaDireccion { get; set; }

    /// <summary>
    /// Teléfono de la empresa al emitir la cotización.
    /// </summary>
    [MaxLength(30)]
    public string? EmpresaTelefono { get; set; }

    /// <summary>
    /// Correo electrónico de la empresa al emitir la cotización.
    /// </summary>
    [MaxLength(150)]
    public string? EmpresaCorreo { get; set; }

    /// <summary>
    /// URL del logotipo de la empresa al emitir la cotización.
    /// </summary>
    [MaxLength(500)]
    public string? EmpresaLogotipoUrl { get; set; }

    #endregion

    #region Datos históricos del cliente

    /// <summary>
    /// Nombre del cliente al crear la cotización.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string ClienteNombre { get; set; } = string.Empty;

    /// <summary>
    /// Identificación del cliente al crear la cotización.
    /// </summary>
    [MaxLength(20)]
    public string? ClienteIdentificacion { get; set; }

    /// <summary>
    /// Dirección del cliente al crear la cotización.
    /// </summary>
    [MaxLength(300)]
    public string? ClienteDireccion { get; set; }

    /// <summary>
    /// Teléfono del cliente al crear la cotización.
    /// </summary>
    [MaxLength(30)]
    public string? ClienteTelefono { get; set; }

    /// <summary>
    /// Correo electrónico del cliente al crear la cotización.
    /// </summary>
    [MaxLength(150)]
    public string? ClienteCorreo { get; set; }

    #endregion

    #region Fechas y moneda

    /// <summary>
    /// Fecha de emisión de la cotización.
    /// </summary>
    public DateTime FechaEmision { get; set; }

    /// <summary>
    /// Fecha hasta la cual es válida la cotización.
    /// </summary>
    public DateTime? FechaVencimiento { get; set; }

    /// <summary>
    /// Código de la moneda utilizada en la cotización.
    /// Se conserva como dato histórico.
    /// </summary>
    [Required]
    [MaxLength(3)]
    public string CodigoMoneda { get; set; } = "USD";

    #endregion

    #region Valores económicos

    /// <summary>
    /// Subtotal de los detalles antes de descuentos e impuestos.
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Descuento total aplicado a la cotización.
    /// </summary>
    public decimal Descuento { get; set; }

    /// <summary>
    /// Total de impuestos calculados en la cotización.
    /// </summary>
    public decimal Impuesto { get; set; }

    /// <summary>
    /// Valor total de la cotización.
    /// </summary>
    public decimal Total { get; set; }

    #endregion

    #region Información comercial

    /// <summary>
    /// Observaciones comerciales de la cotización.
    /// </summary>
    [MaxLength(1000)]
    public string? Observaciones { get; set; }

    /// <summary>
    /// Condiciones comerciales de la cotización.
    /// </summary>
    [MaxLength(2000)]
    public string? Condiciones { get; set; }

    /// <summary>
    /// Motivo por el cual se anuló la cotización.
    /// </summary>
    [MaxLength(500)]
    public string? MotivoAnulacion { get; set; }

    /// <summary>
    /// Fecha en la que se anuló la cotización.
    /// </summary>
    public DateTime? FechaAnulacion { get; set; }

    /// <summary>
    /// Usuario que realizó la anulación.
    /// </summary>
    public int? UsuarioAnulacionId { get; set; }

    #endregion

    #region Control y auditoría

    /// <summary>
    /// Fecha de creación del registro.
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Fecha de la última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    /// <summary>
    /// Notas internas de la cotización.
    /// </summary>
    [MaxLength(1000)]
    public string? Notas { get; set; }

    #endregion

    #region Relaciones

    /// <summary>
    /// Empresa propietaria de la cotización.
    /// </summary>
    public Empresa Empresa { get; set; } = null!;

    /// <summary>
    /// Cliente relacionado con la cotización.
    /// </summary>
    public Cliente Cliente { get; set; } = null!;

    /// <summary>
    /// Detalles que conforman la cotización.
    /// </summary>
    public ICollection<CotizacionDetalle> Detalles { get; set; }
        = new List<CotizacionDetalle>();

    /// <summary>
    /// Título o nombre del trabajo que se está cotizando.
    /// Ejemplo: Ceiling Repair & Painting.
    /// </summary>
    [MaxLength(200)]
    public string? TituloTrabajo { get; set; }

    /// <summary>
    /// Duración estimada para realizar el trabajo cotizado.
    /// Ejemplo: 2-3 working days.
    /// </summary>
    [MaxLength(100)]
    public string? DuracionEstimada { get; set; }


    #endregion
}
