
using System.ComponentModel.DataAnnotations;

namespace MVQRSystems.Application.DTOs.Cotizaciones
{
    /// <summary>
    /// Contiene los datos necesarios para anular una cotización.
    /// </summary>
    public class CotizacionAnularDto
    {
        #region Propiedades

        /// <summary>
        /// Motivo por el cual se anula la cotización.
        /// </summary>
        [Required(ErrorMessage = "El motivo de anulación es obligatorio.")]
        [StringLength(500, ErrorMessage = "El motivo no puede superar los 500 caracteres.")]
        public string Motivo { get; set; } = string.Empty;

        #endregion // Fin de las propiedades.
    }
}
