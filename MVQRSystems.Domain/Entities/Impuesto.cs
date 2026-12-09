
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Domain.Entities;

/// <summary>
/// Representa un impuesto configurable por empresa.
/// Sus porcentajes podrán utilizarse en cotizaciones y futuros módulos.
/// </summary>
public class Impuesto
{
    #region Identificación

    /// <summary>
    /// Identificador único del impuesto.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Empresa propietaria de la configuración del impuesto.
    /// </summary>
    public int EmpresaId { get; set; }

    /// <summary>
    /// Código identificador del impuesto dentro de la empresa.
    /// </summary>
    [Required]
    [MaxLength(30)]
    public string Codigo { get; set; } = string.Empty;

    /// <summary>
    /// Nombre del impuesto.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    #endregion

    #region Configuración del impuesto

    /// <summary>
    /// Porcentaje que se aplicará al concepto correspondiente.
    /// </summary>
    public decimal Porcentaje { get; set; }

    /// <summary>
    /// Descripción opcional del impuesto.
    /// </summary>
    [MaxLength(250)]
    public string? Descripcion { get; set; }

    #endregion

    #region Estado y control

    /// <summary>
    /// Indica si el impuesto está activo.
    /// </summary>
    public bool Estado { get; set; } = true;

    /// <summary>
    /// Fecha de creación del registro.
    /// </summary>
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Fecha de la última actualización.
    /// </summary>
    public DateTime? FechaActualizacion { get; set; }

    /// <summary>
    /// Observaciones internas del impuesto.
    /// </summary>
    [MaxLength(1000)]
    public string? Notas { get; set; }

    #endregion

    #region Relaciones

    /// <summary>
    /// Empresa a la que pertenece el impuesto.
    /// </summary>
    public Empresa Empresa { get; set; } = null!;

    #endregion
}
