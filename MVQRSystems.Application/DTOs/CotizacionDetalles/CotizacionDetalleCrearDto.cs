
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.CotizacionDetalles;

/// <summary>
/// Contiene los datos necesarios para agregar un producto, servicio
/// o actividad descriptiva a una cotización.
/// </summary>
public class CotizacionDetalleCrearDto
{
    #region Identificación y relaciones

    /// <summary>
    /// Identificador del producto del catálogo.
    /// Puede ser nulo para conceptos personalizados.
    /// </summary>
    public int? ProductoId { get; set; }

    /// <summary>
    /// Identificador del impuesto que se aplicará al detalle.
    /// </summary>
    public int? ImpuestoId { get; set; }

    #endregion // Fin de la identificación y relaciones.

    #region Clasificación del detalle

    /// <summary>
    /// Tipo de detalle: Actividad o Servicio.
    /// </summary>
    [Required]
    [RegularExpression("^(Actividad|Servicio)$",
        ErrorMessage = "El tipo de detalle debe ser Actividad o Servicio.")]
    public string TipoDetalle { get; set; } = "Servicio";

    #endregion // Fin de la clasificación del detalle.

    #region Datos comerciales

    /// <summary>
    /// Código del producto o servicio.
    /// </summary>
    [MaxLength(50)]
    public string? Codigo { get; set; }

    /// <summary>
    /// Descripción del producto, servicio o actividad.
    /// </summary>
    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [MaxLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    /// <summary>
    /// Unidad de medida del producto o servicio.
    /// </summary>
    [Required(ErrorMessage = "La unidad de medida es obligatoria.")]
    [MaxLength(30)]
    public string UnidadMedida { get; set; } = string.Empty;

    /// <summary>
    /// Cantidad cotizada.
    /// </summary>
    [Range(typeof(decimal), "0.0001", "999999999999.9999",
        ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public decimal Cantidad { get; set; }

    /// <summary>
    /// Precio unitario propuesto para la cotización.
    /// </summary>
    [Range(typeof(decimal), "0", "9999999999999999.99",
        ErrorMessage = "El precio unitario no puede ser negativo.")]
    public decimal PrecioUnitario { get; set; }

    /// <summary>
    /// Porcentaje de descuento aplicado al detalle.
    /// </summary>
    [Range(typeof(decimal), "0", "100",
        ErrorMessage = "El descuento debe estar entre 0 y 100.")]
    public decimal DescuentoPorcentaje { get; set; }

    /// <summary>
    /// Notas adicionales del detalle.
    /// </summary>
    [MaxLength(1000)]
    public string? Notas { get; set; }

    #endregion // Fin de los datos comerciales.
}
