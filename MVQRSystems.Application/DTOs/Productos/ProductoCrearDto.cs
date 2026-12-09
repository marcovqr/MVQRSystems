
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.Productos;

/// <summary>
/// Contiene los datos necesarios para registrar
/// un nuevo producto en el catálogo de la empresa.
/// </summary>
public class ProductoCrearDto
{
    #region Datos de identificación

    /// <summary>
    /// Identificador de la categoría a la que pertenece el producto.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría válida.")]
    public int CategoriaProductoId { get; set; }

    /// <summary>
    /// Código interno del producto dentro de la empresa.
    /// </summary>
    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(50, ErrorMessage = "El código no puede superar los 50 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre comercial del producto.
    /// </summary>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(200, ErrorMessage = "El nombre no puede superar los 200 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Descripción detallada del producto.
    /// </summary>
    [StringLength(1000, ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
    public string? Descripcion { get; set; }

    /// <summary>
    /// Unidad de medida utilizada para comercializar el producto.
    /// Ejemplos: Unidad, Metro, Kilogramo, Metro cuadrado.
    /// </summary>
    [Required(ErrorMessage = "La unidad de medida es obligatoria.")]
    [StringLength(30, ErrorMessage = "La unidad de medida no puede superar los 30 caracteres.")]
    public string UnidadMedida { get; set; } = string.Empty;

    #endregion // Fin de los datos de identificación.

    #region Información comercial

    /// <summary>
    /// Precio de venta del producto.
    /// </summary>
    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ErrorMessage = "El precio de venta debe ser mayor que cero.")]
    public decimal PrecioVenta { get; set; }

    /// <summary>
    /// Costo referencial utilizado para estimaciones y cotizaciones.
    /// </summary>
    [Range(typeof(decimal), "0", "9999999999999999.99",
        ErrorMessage = "El costo referencial no puede ser negativo.")]
    public decimal? CostoReferencial { get; set; }

    /// <summary>
    /// Dirección de almacenamiento de la imagen del producto.
    /// </summary>
    [StringLength(500, ErrorMessage = "La dirección de la imagen no puede superar los 500 caracteres.")]
    public string? ImagenUrl { get; set; }

    #endregion // Fin de la información comercial.

    #region Información adicional

    /// <summary>
    /// Observaciones adicionales del producto.
    /// </summary>
    [StringLength(1000, ErrorMessage = "Las notas no pueden superar los 1000 caracteres.")]
    public string? Notas { get; set; }

    #endregion // Fin de la información adicional.
}
