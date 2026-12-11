
namespace MVQRSystems.Application.DTOs.Documentos
{
    /// <summary>
    /// Contiene toda la información necesaria para generar el PDF
    /// de una cotización utilizando sus datos históricos.
    /// </summary>
    public class CotizacionPdfDto
    {
        #region Información general de la cotización

        public int Id { get; set; }

        public string Numero { get; set; } = string.Empty;

        public DateTime FechaEmision { get; set; }

        public DateTime? FechaVencimiento { get; set; }

        public string TituloTrabajo { get; set; } = string.Empty;

        public string? DuracionEstimada { get; set; }

        public string CodigoMoneda { get; set; } = "USD";

        /// <summary>
        /// Indica si el PDF debe mostrar cantidades y precios unitarios.
        /// False: muestra únicamente los importes en la columna TOTAL.
        /// True: muestra el desglose de cada actividad y servicio.
        /// </summary>
        public bool MostrarPreciosPorActividad { get; set; } = false;

        #endregion // Fin de la información general.

        #region Información de la empresa

        public string EmpresaNombre { get; set; } = string.Empty;

        public string? EmpresaRuc { get; set; }

        public string? EmpresaDireccion { get; set; }

        public string? EmpresaTelefono { get; set; }

        public string? EmpresaCorreo { get; set; }

        public string? EmpresaLogotipoUrl { get; set; }

        #endregion // Fin de la información de la empresa.

        #region Información del cliente

        public string Cliente { get; set; } = string.Empty;

        public string? IdentificacionCliente { get; set; }

        public string? DireccionCliente { get; set; }

        public string? TelefonoCliente { get; set; }

        public string? CorreoCliente { get; set; }

        #endregion // Fin de la información del cliente.

        #region Información económica

        public decimal Subtotal { get; set; }

        public decimal Descuento { get; set; }

        public decimal Impuesto { get; set; }

        public decimal Total { get; set; }

        #endregion // Fin de la información económica.

        #region Observaciones y condiciones

        public string? Observaciones { get; set; }

        public string? Condiciones { get; set; }

        #endregion // Fin de observaciones y condiciones.

        #region Detalles de la cotización

        public List<CotizacionPdfDetalleDto> Detalles { get; set; } = new();

        #endregion // Fin de los detalles de la cotización.
    }

    /// <summary>
    /// Representa una actividad o servicio dentro del PDF.
    /// </summary>
    public class CotizacionPdfDetalleDto
    {
        #region Información del detalle

        public string TipoDetalle { get; set; } = string.Empty;

        public string? Codigo { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public decimal Cantidad { get; set; }

        public string? UnidadMedida { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal DescuentoPorcentaje { get; set; }

        public decimal DescuentoValor { get; set; }

        public decimal PorcentajeImpuesto { get; set; }

        public decimal ValorImpuesto { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Total { get; set; }

        public string? Notas { get; set; }

        #endregion // Fin de la información del detalle.
    }
}
