
using System.Globalization;
using MVQRSystems.Application.DTOs.Documentos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MVQRSystems.Infrastructure.Documents.Cotizaciones
{
    /// <summary>
    /// Construye el encabezado corporativo del documento PDF.
    /// </summary>
    public class PdfHeader : IComponent
    {
        #region Dependencias

        /// <summary>
        /// Información de la cotización que se mostrará en el encabezado.
        /// </summary>
        private readonly CotizacionPdfDto _cotizacion;

        #endregion // Fin de las dependencias.

        #region Constructor

        /// <summary>
        /// Inicializa el componente con los datos de la cotización.
        /// </summary>
        /// <param name="cotizacion">Datos de la cotización.</param>
        public PdfHeader(CotizacionPdfDto cotizacion)
        {
            _cotizacion = cotizacion;
        }

        #endregion // Fin del constructor.

        #region Construcción del encabezado

        /// <summary>
        /// Construye visualmente el encabezado corporativo.
        /// </summary>
        /// <param name="container">Contenedor donde se dibujará el encabezado.</param>
        public void Compose(IContainer container)
        {
            container
                .PaddingBottom(12)
                .Column(contenedor =>
                {
                    contenedor.Item()
                        .Row(fila =>
                        {
                            // Información principal de la empresa.
                            fila.RelativeItem(2.2f)
                                .AlignMiddle()
                                .Column(columna =>
                                {
                                    columna.Item()
                                        .Text(_cotizacion.EmpresaNombre)
                                        .FontSize(15)
                                        .Bold()
                                        .FontColor("#23364D");
                                });

                            // Datos de contacto de la empresa.
                            fila.RelativeItem(2.3f)
                                .AlignMiddle()
                                .PaddingLeft(8)
                                .Column(columna =>
                                {
                                    if (!string.IsNullOrWhiteSpace(_cotizacion.EmpresaDireccion))
                                    {
                                        columna.Item()
                                            .Text(_cotizacion.EmpresaDireccion)
                                            .FontSize(8)
                                            .FontColor("#666666");
                                    }

                                    if (!string.IsNullOrWhiteSpace(_cotizacion.EmpresaTelefono))
                                    {
                                        columna.Item()
                                            .PaddingTop(3)
                                            .Text(_cotizacion.EmpresaTelefono)
                                            .FontSize(8)
                                            .FontColor("#666666");
                                    }

                                    if (!string.IsNullOrWhiteSpace(_cotizacion.EmpresaCorreo))
                                    {
                                        columna.Item()
                                            .PaddingTop(3)
                                            .Text(_cotizacion.EmpresaCorreo)
                                            .FontSize(8)
                                            .FontColor("#666666");
                                    }
                                });

                            // Banda corporativa del documento.
                            fila.RelativeItem(2.1f)
                                .AlignMiddle()
                                .Row(banda =>
                                {
                                    // Franja decorativa beige.
                                    banda.ConstantItem(7)
                                        .Background("#C5AD8A");

                                    // Fondo azul navy con los datos del documento.
                                    banda.RelativeItem()
                                        .Background("#23364D")
                                        .PaddingVertical(10)
                                        .PaddingHorizontal(8)
                                        .Column(columna =>
                                        {
                                            columna.Item()
                                                .AlignCenter()
                                                .Text("ESTIMATE")
                                                .FontSize(19)
                                                .Bold()
                                                .FontColor("#FFFFFF");

                                            columna.Item()
                                                .PaddingTop(3)
                                                .AlignCenter()
                                                .Text(texto =>
                                                {
                                                    texto.Span("No. ")
                                                        .FontSize(9)
                                                        .FontColor("#FFFFFF");

                                                    texto.Span(_cotizacion.Numero)
                                                        .FontSize(10)
                                                        .Bold()
                                                        .FontColor("#C5AD8A");
                                                });

                                            columna.Item()
                                                .PaddingTop(3)
                                                .AlignCenter()
                                                .Text(
                                                    $"Issue Date: {_cotizacion.FechaEmision.ToString("MMM dd, yyyy", CultureInfo.InvariantCulture)}")
                                                .FontSize(7)
                                                .FontColor("#FFFFFF");
                                        });
                                });
                        });

                    // Separador corporativo inferior.
                    contenedor.Item()
                        .PaddingTop(12)
                        .Height(2)
                        .Background("#C5AD8A");
                });
        }

        #endregion // Fin de la construcción del encabezado.
    }
}
