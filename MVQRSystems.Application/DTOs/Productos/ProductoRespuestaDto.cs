
namespace MVQRSystems.Application.DTOs.Productos;

/// <summary>
/// Contiene la información de un producto que será
/// devuelta por los endpoints de la API.
/// </summary>
public class ProductoRespuestaDto
{
    #region Datos de identificación

    /// <summary>
    /// Identificador único del producto.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador de la categoría del producto.
    /// </summary>
    public int CategoriaProductoId { get; set; }

    /// <summary>
    /// Nombre de la categoría a la que pertenece el producto.
    /// </summary>
    public string NombreCategoria { get; set; } = string.Empty;

    /// <summary>
    /// Código interno del producto.
    /// </summary>
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre comercial del producto.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Descripción detallada del producto.
    /// </summary>
    public string? Descripcion { get; set; }

    /// <summary>
    /// Unidad de medida utilizada para comercializar el producto.
    /// </summary>
    public string UnidadMedida { get; set; } = string.Empty;

    #endregion // Fin de los datos de identificación.

    #region Información comercial

    /// <summary>
    /// Precio de venta del producto.
    /// </summary>
    public decimal PrecioVenta { get; set; }

    /// <summary>
    /// Costo referencial utilizado para estimaciones y cotizaciones.
    /// </summary>
    public decimal? CostoReferencial { get; set; }

    /// <summary>
    /// Dirección de almacenamiento de la imagen del producto.
    /// </summary>
    public string? ImagenUrl { get; set; }

    #endregion // Fin de la información comercial.

    #region Información de control

    /// <summary>
    /// Observaciones adicionales del producto.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Indica si el producto se encuentra activo.
    /// </summary>
    public bool Estado { get; set; }

    /// <summary>
    /// Fecha y hora UTC de creación del producto.
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Fecha y hora UTC de la última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    #endregion // Fin de la información de control.
}
