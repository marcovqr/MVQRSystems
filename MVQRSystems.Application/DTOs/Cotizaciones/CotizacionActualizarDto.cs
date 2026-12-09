
using System.ComponentModel.DataAnnotations;
using MVQRSystems.Application.DTOs.CotizacionDetalles;

namespace MVQRSystems.Application.DTOs.Cotizaciones
{
    /// <summary>
    /// DTO para actualizar una cotización existente y reemplazar sus detalles.
    /// </summary>
    public class CotizacionActualizarDto
    {
        #region Datos generales

        /// <summary>
        /// Identificador del cliente al que se dirige la cotización.
        /// </summary>
        [Required(ErrorMessage = "El cliente es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El cliente seleccionado no es válido.")]
        public int ClienteId { get; set; }

        /// <summary>
        /// Fecha hasta la cual será válida la cotización.
        /// </summary>
        public DateTime? FechaVencimiento { get; set; }

        #endregion

        #region Valores y condiciones

        /// <summary>
        /// Descuento general aplicado a la cotización.
        /// </summary>
        [Range(typeof(decimal), "0", "9999999999999999",
            ErrorMessage = "El descuento no puede ser negativo.")]
        public decimal Descuento { get; set; }

        /// <summary>
        /// Observaciones generales de la cotización.
        /// </summary>
        [StringLength(1000, ErrorMessage = "Las observaciones no pueden superar los 1000 caracteres.")]
        public string? Observaciones { get; set; }

        /// <summary>
        /// Condiciones comerciales de la cotización.
        /// </summary>
        [StringLength(2000, ErrorMessage = "Las condiciones no pueden superar los 2000 caracteres.")]
        public string? Condiciones { get; set; }

        /// <summary>
        /// Notas internas de la cotización.
        /// </summary>
        [StringLength(1000, ErrorMessage = "Las notas no pueden superar los 1000 caracteres.")]
        public string? Notas { get; set; }

        #endregion

        #region Detalles de la cotización

        /// <summary>
        /// Lista completa de detalles que reemplazará los detalles actuales.
        /// </summary>
        [Required(ErrorMessage = "Debe ingresar al menos un detalle.")]
        [MinLength(1, ErrorMessage = "La cotización debe contener al menos un detalle.")]
        public List<CotizacionDetalleCrearDto> Detalles { get; set; } = new();

        #endregion
    }
}
