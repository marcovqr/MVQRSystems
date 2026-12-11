

namespace MVQRSystems.Application.Interfaces.Documentos
{
    /// <summary>
    /// Define las operaciones para generar documentos PDF de cotizaciones.
    /// </summary>
    public interface ICotizacionPdfService
    {
        #region Generación de documentos PDF

        /// <summary>
        /// Genera el documento PDF de una cotización perteneciente a una empresa.
        /// </summary>
        /// <param name="empresaId">
        /// Identificador de la empresa propietaria de la cotización.
        /// </param>
        /// <param name="cotizacionId">
        /// Identificador de la cotización que se desea generar.
        /// </param>
        /// <param name="cancellationToken">
        /// Token para cancelar la operación si es necesario.
        /// </param>
        /// <returns>
        /// Los bytes del documento PDF generado.
        /// </returns>
        Task<byte[]> GenerarPdfAsync(
            int empresaId,
            int cotizacionId,
            CancellationToken cancellationToken = default);

        #endregion // Fin de la generación de documentos PDF.
    }
}
