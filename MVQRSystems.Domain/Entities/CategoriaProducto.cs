
namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa una categoría utilizada para clasificar
/// los productos registrados por una empresa.
/// </summary>
public class CategoriaProducto
{
    #region Identificación

    /// <summary>
    /// Identificador único de la categoría.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Identificador de la empresa propietaria de la categoría.
    /// </summary>
    public int EmpresaId { get; set; }

    /// <summary>
    /// Código interno de identificación de la categoría.
    /// </summary>
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre descriptivo de la categoría.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Descripción adicional de la categoría.
    /// </summary>
    public string? Descripcion { get; set; }

    #endregion // Fin de los datos de identificación.

    #region Información de control

    /// <summary>
    /// Observaciones adicionales de la categoría.
    /// Admite un máximo de 1000 caracteres.
    /// </summary>
    public string? Notas { get; set; }

    /// <summary>
    /// Indica si la categoría se encuentra activa.
    /// </summary>
    public bool Estado { get; set; } = true;

    /// <summary>
    /// Fecha y hora UTC de creación de la categoría.
    /// </summary>
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha y hora UTC de la última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    #endregion // Fin de la información de control.

    #region Relaciones

    /// <summary>
    /// Empresa propietaria de esta categoría.
    /// </summary>
    public Empresa Empresa { get; set; } = null!;

    /// <summary>
    /// Productos asociados a esta categoría.
    /// </summary>
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();

    #endregion // Fin de las relaciones.
}

