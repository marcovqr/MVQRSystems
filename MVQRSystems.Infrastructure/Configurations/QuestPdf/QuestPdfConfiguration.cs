using QuestPDF.Infrastructure;

namespace MVQRSystems.Infrastructure.Configuration.QuestPdf
{
    /// <summary>
    /// Configura las opciones generales de la biblioteca QuestPDF.
    /// </summary>
    public static class QuestPdfConfiguration
    {
        #region Configuración de licencia

        /// <summary>
        /// Establece el tipo de licencia que utilizará QuestPDF.
        /// </summary>
        public static void Configure()
        {
            // Configurar QuestPDF para utilizar la licencia Community.
            QuestPDF.Settings.License = LicenseType.Community;
        }

        #endregion // Fin de la configuración de licencia.
    }
}