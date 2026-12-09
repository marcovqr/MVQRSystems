
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.Impuestos;

/// <summary>
/// Contiene los datos permitidos para actualizar un impuesto.
/// </summary>
public class ImpuestoActualizarDto
{
    #region Información del impuesto

    /// <summary>
    /// Código identificador del impuesto.
    /// </summary>
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(30, ErrorMessage = "El código no puede superar los 30 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del impuesto.
    /// </summary>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Porcentaje aplicable al impuesto.
    /// </summary>
    [Range(typeof(decimal), "0", "100",
        ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    public decimal Porcentaje { get; set; }

    /// <summary>
    /// Descripción opcional del impuesto.
    /// </summary>
    [MaxLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres.")]
    public string? Descripcion { get; set; }

    /// <summary>
    /// Notas internas del impuesto.
    /// </summary>
    [MaxLength(1000, ErrorMessage = "Las notas no pueden superar los 1000 caracteres.")]
    public string? Notas { get; set; }

    #endregion
}
