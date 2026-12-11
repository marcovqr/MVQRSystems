
using MVQRSystems.Application.DTOs.CotizacionDetalles;

namespace MVQRSystems.Application.DTOs.Cotizaciones
{
    /// <summary>
    /// DTO de respuesta con la información completa de una cotización.
    /// </summary>
    public class CotizacionRespuestaDto
    {
        #region Identificación

        /// <summary>
        /// Identificador único de la cotización.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Número consecutivo de la cotización.
        /// </summary>
        public string Numero { get; set; } = string.Empty;

        /// <summary>
        /// Estado actual de la cotización.
        /// </summary>
        public string Estado { get; set; } = string.Empty;

        #endregion

        #region Datos de la empresa

        /// <summary>
        /// Nombre de la empresa que emite la cotización.
        /// </summary>
        public string EmpresaNombre { get; set; } = string.Empty;

        /// <summary>
        /// RUC de la empresa.
        /// </summary>
        public string? EmpresaRuc { get; set; }

        /// <summary>
        /// Dirección de la empresa.
        /// </summary>
        public string? EmpresaDireccion { get; set; }

        /// <summary>
        /// Teléfono de la empresa.
        /// </summary>
        public string? EmpresaTelefono { get; set; }

        /// <summary>
        /// Correo electrónico de la empresa.
        /// </summary>
        public string? EmpresaCorreo { get; set; }

        /// <summary>
        /// URL del logotipo de la empresa.
        /// </summary>
        public string? EmpresaLogotipoUrl { get; set; }

        #endregion

        #region Datos del cliente

        /// <summary>
        /// Identificador del cliente.
        /// </summary>
        public int ClienteId { get; set; }

        /// <summary>
        /// Nombre histórico del cliente en la cotización.
        /// </summary>
        public string ClienteNombre { get; set; } = string.Empty;

        /// <summary>
        /// Identificación del cliente.
        /// </summary>
        public string? ClienteIdentificacion { get; set; }

        /// <summary>
        /// Dirección del cliente.
        /// </summary>
        public string? ClienteDireccion { get; set; }

        /// <summary>
        /// Teléfono del cliente.
        /// </summary>
        public string? ClienteTelefono { get; set; }

        /// <summary>
        /// Correo electrónico del cliente.
        /// </summary>
        public string? ClienteCorreo { get; set; }

        #endregion

        #region Información del trabajo

        /// <summary>
        /// Título o nombre del trabajo que se está cotizando.
        /// </summary>
        public string? TituloTrabajo { get; set; }

        /// <summary>
        /// Duración estimada para realizar el trabajo.
        /// </summary>
        public string? DuracionEstimada { get; set; }

        #endregion // Fin de la información del trabajo.


        #region Fechas y moneda

        /// <summary>
        /// Fecha de emisión de la cotización.
        /// </summary>
        public DateTime FechaEmision { get; set; }

        /// <summary>
        /// Fecha de vencimiento de la cotización.
        /// </summary>
        public DateTime? FechaVencimiento { get; set; }

        /// <summary>
        /// Código de moneda utilizado en la cotización.
        /// </summary>
        public string CodigoMoneda { get; set; } = "USD";

        #endregion

        #region Valores económicos

        /// <summary>
        /// Subtotal de los detalles antes de descuentos e impuestos.
        /// </summary>
        public decimal Subtotal { get; set; }

        /// <summary>
        /// Descuento general aplicado a la cotización.
        /// </summary>
        public decimal Descuento { get; set; }

        /// <summary>
        /// Valor total de los impuestos.
        /// </summary>
        public decimal Impuesto { get; set; }

        /// <summary>
        /// Total final de la cotización.
        /// </summary>
        public decimal Total { get; set; }

        #endregion

        #region Observaciones y condiciones

        /// <summary>
        /// Observaciones generales.
        /// </summary>
        public string? Observaciones { get; set; }

        /// <summary>
        /// Condiciones comerciales.
        /// </summary>
        public string? Condiciones { get; set; }

        /// <summary>
        /// Notas internas.
        /// </summary>
        public string? Notas { get; set; }

        #endregion

        #region Anulación

        /// <summary>
        /// Motivo por el cual se anuló la cotización.
        /// </summary>
        public string? MotivoAnulacion { get; set; }

        /// <summary>
        /// Fecha en que se anuló la cotización.
        /// </summary>
        public DateTime? FechaAnulacion { get; set; }

        /// <summary>
        /// Identificador del usuario que anuló la cotización.
        /// </summary>
        public int? UsuarioAnulacionId { get; set; }

        #endregion

        #region Auditoría y fechas de registro

        /// <summary>
        /// Fecha de creación del registro.
        /// </summary>
        public DateTime FechaCreacion { get; set; }

        /// <summary>
        /// Fecha de la última actualización.
        /// </summary>
        public DateTime? FechaActualizacion { get; set; }

        #endregion

        #region Detalles

        /// <summary>
        /// Lista de productos, servicios o conceptos de la cotización.
        /// </summary>
        public List<CotizacionDetalleRespuestaDto> Detalles { get; set; } = new();

        #endregion
    }
}
