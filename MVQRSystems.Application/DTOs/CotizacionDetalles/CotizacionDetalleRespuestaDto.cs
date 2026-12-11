
namespace MVQRSystems.Application.DTOs.CotizacionDetalles;

/// <summary>
/// Contiene la información de un detalle de cotización para su consulta.
/// </summary>
public class CotizacionDetalleRespuestaDto
{
    #region Identificación

    /// <summary>
    /// Identificador único del detalle.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador del producto relacionado, si corresponde.
    /// </summary>
    public int? ProductoId { get; set; }

    /// <summary>
    /// Identificador del impuesto aplicado, si corresponde.
    /// </summary>
    public int? ImpuestoId { get; set; }

    /// <summary>
    /// Nombre del impuesto aplicado.
    /// </summary>
    public string? NombreImpuesto { get; set; }

    #region Clasificación del detalle

    /// <summary>
    /// Tipo de detalle: Actividad o Servicio.
    /// </summary>
    public string TipoDetalle { get; set; } = "Servicio";

    #endregion // Fin de la clasificación del detalle.


    #endregion

    #region Datos históricos del producto o servicio

    /// <summary>
    /// Código del producto o servicio.
    /// </summary>
    public string? Codigo { get; set; }

    /// <summary>
    /// Descripción del producto o servicio.
    /// </summary>
    public string Descripcion { get; set; } = string.Empty;

    /// <summary>
    /// Unidad de medida.
    /// </summary>
    public string UnidadMedida { get; set; } = string.Empty;

    #endregion

    #region Cantidades y valores comerciales

    /// <summary>
    /// Cantidad cotizada.
    /// </summary>
    public decimal Cantidad { get; set; }

    /// <summary>
    /// Precio unitario aplicado.
    /// </summary>
    public decimal PrecioUnitario { get; set; }

    /// <summary>
    /// Porcentaje de descuento aplicado.
    /// </summary>
    public decimal DescuentoPorcentaje { get; set; }

    /// <summary>
    /// Valor monetario del descuento.
    /// </summary>
    public decimal DescuentoValor { get; set; }

    #endregion

    #region Impuestos

    /// <summary>
    /// Porcentaje del impuesto conservado históricamente.
    /// </summary>
    public decimal PorcentajeImpuesto { get; set; }

    /// <summary>
    /// Valor monetario del impuesto.
    /// </summary>
    public decimal ValorImpuesto { get; set; }

    #endregion

    #region Totales

    /// <summary>
    /// Importe después del descuento y antes del impuesto.
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Importe total incluyendo el impuesto.
    /// </summary>
    public decimal Total { get; set; }

    #endregion

    #region Información adicional

    /// <summary>
    /// Notas del detalle.
    /// </summary>
    public string? Notas { get; set; }

    #endregion
}
