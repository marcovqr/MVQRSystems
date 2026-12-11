
using QuestPDF.Helpers;

namespace MVQRSystems.Infrastructure.Documents.Cotizaciones
{
    /// <summary>
    /// Centraliza los estilos visuales utilizados
    /// en los documentos PDF de MVQR Systems.
    /// </summary>
    public static class PdfStyles
    {
        #region Colores corporativos

        /// <summary>
        /// Azul marino utilizado en encabezados y títulos.
        /// </summary>
        public const string ColorPrimario = "#23364D";

        /// <summary>
        /// Beige utilizado en detalles y separadores.
        /// </summary>
        public const string ColorSecundario = "#C5AD8A";

        /// <summary>
        /// Gris claro utilizado en fondos de secciones.
        /// </summary>
        public const string ColorFondo = "#F2F3F5";

        /// <summary>
        /// Color utilizado para textos secundarios.
        /// </summary>
        public const string ColorTextoSecundario = "#666666";

        /// <summary>
        /// Color utilizado para bordes y separadores.
        /// </summary>
        public const string ColorBorde = "#D9DDE3";

        /// <summary>
        /// Color blanco para textos sobre fondos oscuros.
        /// </summary>
        public const string ColorBlanco = "#FFFFFF";

        #endregion

        #region Tamaños de texto

        public const float TamanoTitulo = 22;
        public const float TamanoSubtitulo = 12;
        public const float TamanoTexto = 9;
        public const float TamanoTextoPequeno = 8;

        #endregion

        #region Tipografía

        /// <summary>
        /// Familia tipográfica principal del documento.
        /// </summary>
        public const string FuentePrincipal = "Lato";

        #endregion
    }
}
