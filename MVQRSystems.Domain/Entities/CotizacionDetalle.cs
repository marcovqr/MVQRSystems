
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa un producto o servicio incluido en una cotización.
/// Conserva una copia histórica de sus datos comerciales y valores aplicados.
/// </summary>
public class CotizacionDetalle
{
    #region Identificación y relaciones

    /// <summary>
    /// Identificador único del detalle.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador de la cotización a la que pertenece.
    /// </summary>
    public int CotizacionId { get; set; }

    /// <summary>
    /// Identificador del producto del catálogo, cuando corresponda.
    /// Puede ser nulo para conceptos personalizados.
    /// </summary>
    public int? ProductoId { get; set; }

    /// <summary>
    /// Identificador del impuesto aplicado al detalle.
    /// Puede ser nulo cuando no se aplique un impuesto configurado.
    /// </summary>
    public int? ImpuestoId { get; set; }

    /// <summary>
    /// Tipo de detalle de la cotización.
    /// Permite distinguir actividades descriptivas,
    /// productos, servicios y mano de obra.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string TipoDetalle { get; set; } = string.Empty;


    #endregion

    #region Datos históricos del producto o servicio

    /// <summary>
    /// Código del producto o servicio al momento de cotizar.
    /// </summary>
    [MaxLength(50)]
    public string? Codigo { get; set; }

    /// <summary>
    /// Descripción del producto o servicio al momento de cotizar.
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    /// <summary>
    /// Unidad de medida utilizada en la cotización.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string UnidadMedida { get; set; } = string.Empty;

    #endregion

    #region Cantidades y valores comerciales

    /// <summary>
    /// Cantidad cotizada del producto o servicio.
    /// </summary>
    public decimal Cantidad { get; set; }

    /// <summary>
    /// Precio unitario aplicado al momento de cotizar.
    /// </summary>
    public decimal PrecioUnitario { get; set; }

    /// <summary>
    /// Porcentaje de descuento aplicado al detalle.
    /// </summary>
    public decimal DescuentoPorcentaje { get; set; }

    /// <summary>
    /// Valor monetario del descuento aplicado.
    /// </summary>
    public decimal DescuentoValor { get; set; }

    #endregion

    #region Impuestos

    /// <summary>
    /// Porcentaje del impuesto aplicado al momento de cotizar.
    /// Se conserva como dato histórico.
    /// </summary>
    public decimal PorcentajeImpuesto { get; set; }

    /// <summary>
    /// Valor monetario del impuesto calculado.
    /// </summary>
    public decimal ValorImpuesto { get; set; }

    #endregion

    #region Totales

    /// <summary>
    /// Importe del detalle después de aplicar el descuento
    /// y antes de agregar el impuesto.
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Importe total del detalle incluyendo el impuesto.
    /// </summary>
    public decimal Total { get; set; }

    #endregion

    #region Información adicional

    /// <summary>
    /// Notas internas del detalle de la cotización.
    /// </summary>
    [MaxLength(1000)]
    public string? Notas { get; set; }

    #endregion

    #region Relaciones

    /// <summary>
    /// Cotización a la que pertenece este detalle.
    /// </summary>
    public Cotizacion Cotizacion { get; set; } = null!;

    /// <summary>
    /// Producto del catálogo relacionado, si corresponde.
    /// </summary>
    public Producto? Producto { get; set; }

    /// <summary>
    /// Impuesto configurado relacionado, si corresponde.
    /// </summary>
    public Impuesto? Impuesto { get; set; }
    /// <summary>
    /// Indica si el detalle se encuentra vigente en la cotización.
    /// Los detalles reemplazados se conservan con Estado = false.
    /// </summary>
    public bool Estado { get; set; } = true;

    #endregion
}
