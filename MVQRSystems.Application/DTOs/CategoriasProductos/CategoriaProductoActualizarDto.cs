
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.CategoriasProductos;

/// <summary>
/// Contiene los datos necesarios para actualizar
/// una categoría de productos existente.
/// </summary>
public class CategoriaProductoActualizarDto
{
    #region Datos de la categoría

    /// <summary>
    /// Código interno de identificación de la categoría.
    /// </summary>
    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(30, ErrorMessage = "El código no puede superar los 30 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre descriptivo de la categoría.
    /// </summary>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Descripción opcional de la categoría.
    /// </summary>
    [StringLength(500, ErrorMessage = "La descripción no puede superar los 500 caracteres.")]
    public string? Descripcion { get; set; }

    #endregion // Fin de los datos de la categoría.

    #region Información adicional

    /// <summary>
    /// Observaciones adicionales de la categoría.
    /// </summary>
    [StringLength(1000, ErrorMessage = "Las notas no pueden superar los 1000 caracteres.")]
    public string? Notas { get; set; }

    #endregion // Fin de la información adicional.
}
