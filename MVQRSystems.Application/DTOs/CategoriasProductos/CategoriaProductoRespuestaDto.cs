
namespace MVQRSystems.Application.DTOs.CategoriasProductos;

/// <summary>
/// Contiene la información de una categoría de productos
/// que será devuelta por los endpoints de la API.
/// </summary>
public class CategoriaProductoRespuestaDto
{
    #region Datos de identificación

    /// <summary>
    /// Identificador único de la categoría.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Código interno de identificación de la categoría.
    /// </summary>
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre descriptivo de la categoría.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Descripción de la categoría.
    /// </summary>
    public string? Descripcion { get; set; }

    #endregion // Fin de los datos de identificación.

    #region Información adicional

    /// <summary>
    /// Observaciones adicionales de la categoría.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Indica si la categoría se encuentra activa.
    /// </summary>
    public bool Estado { get; set; }

    /// <summary>
    /// Fecha y hora UTC de creación de la categoría.
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Fecha y hora UTC de la última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    #endregion // Fin de la información adicional.
}
