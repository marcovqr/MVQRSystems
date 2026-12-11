
using MVQRSystems.Application.Interfaces.Documentos;
using MVQRSystems.Infrastructure.Documents.Cotizaciones;
using QuestPDF.Fluent;

namespace MVQRSystems.Infrastructure.Services
{
    /// <summary>
    /// Implementa la generación de documentos PDF de cotizaciones.
    /// </summary>
    public class CotizacionPdfService : ICotizacionPdfService
    {
        #region Dependencias

        /// <summary>
        /// Servicio encargado de recuperar los datos de la cotización.
        /// </summary>
        private readonly CotizacionPdfDataService _dataService;

        #endregion // Fin de las dependencias.

        #region Constructor

        /// <summary>
        /// Inicializa el servicio generador de documentos PDF.
        /// </summary>
        /// <param name="dataService">Servicio de consulta de datos.</param>
        public CotizacionPdfService(CotizacionPdfDataService dataService)
        {
            _dataService = dataService;
        }

        #endregion // Fin del constructor.

        #region Generación de documentos PDF

        /// <summary>
        /// Genera el PDF de una cotización perteneciente a una empresa.
        /// </summary>
        /// <param name="empresaId">Identificador de la empresa.</param>
        /// <param name="cotizacionId">Identificador de la cotización.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>Contenido binario del documento PDF.</returns>
        public async Task<byte[]> GenerarPdfAsync(
            int empresaId,
            int cotizacionId,
            CancellationToken cancellationToken = default)
        {
            // Recuperar los datos históricos de la cotización.
            var cotizacion = await _dataService.ObtenerDatosAsync(
                empresaId,
                cotizacionId,
                cancellationToken);

            // Construir el documento PDF.
            var documento = new CotizacionPdfDocument(cotizacion);

            // Generar el PDF en memoria y devolver sus bytes.
            return documento.GeneratePdf();
        }

        #endregion // Fin de la generación de documentos PDF.
    }
}
