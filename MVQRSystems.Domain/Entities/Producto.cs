
namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa un producto del catálogo comercial de una empresa.
/// Esta entidad almacena información para cotizaciones, compras
/// y futuras operaciones de inventario.
/// </summary>
public class Producto
{
    #region Identificación

    /// <summary>
    /// Identificador único del producto.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador de la empresa propietaria del producto.
    /// </summary>
    public int EmpresaId { get; set; }

    /// <summary>
    /// Identificador de la categoría a la que pertenece el producto.
    /// </summary>
    public int CategoriaProductoId { get; set; }

    /// <summary>
    /// Código interno del producto dentro de la empresa.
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
    /// Ejemplos: Unidad, Metro, Kilogramo, Metro cuadrado.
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
    /// No representa el costo real de inventario.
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
    /// Admite un máximo de 1000 caracteres.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Indica si el producto se encuentra activo.
    /// </summary>
    public bool Estado { get; set; } = true;

    /// <summary>
    /// Fecha y hora UTC de creación del producto.
    /// </summary>
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha y hora UTC de la última actualización del producto.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    #endregion // Fin de la información de control.

    #region Relaciones

    /// <summary>
    /// Empresa propietaria del producto.
    /// </summary>
    public Empresa Empresa { get; set; } = null!;

    /// <summary>
    /// Categoría a la que pertenece el producto.
    /// </summary>
    public CategoriaProducto CategoriaProducto { get; set; } = null!;

    #endregion // Fin de las relaciones.
}
