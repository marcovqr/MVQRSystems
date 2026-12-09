
namespace MVQRSystems.Application.DTOs.Impuestos;

/// <summary>
/// Contiene la información de un impuesto para su consulta.
/// </summary>
public class ImpuestoRespuestaDto
{
    #region Identificación

    /// <summary>
    /// Identificador único del impuesto.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Código identificador del impuesto.
    /// </summary>
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del impuesto.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;

    #endregion

    #region Información del impuesto

    /// <summary>
    /// Porcentaje aplicable al impuesto.
    /// </summary>
    public decimal Porcentaje { get; set; }

    /// <summary>
    /// Descripción del impuesto.
    /// </summary>
    public string? Descripcion { get; set; }

    /// <summary>
    /// Notas internas del impuesto.
    /// </summary>
    public string? Notas { get; set; }

    #endregion

    #region Estado y fechas

    /// <summary>
    /// Indica si el impuesto está activo.
    /// </summary>
    public bool Estado { get; set; }

    /// <summary>
    /// Fecha de creación del impuesto.
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Fecha de la última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    #endregion
}
