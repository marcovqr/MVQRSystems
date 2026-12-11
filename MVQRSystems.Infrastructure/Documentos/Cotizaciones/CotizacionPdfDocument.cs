
using MVQRSystems.Application.DTOs.Documentos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MVQRSystems.Infrastructure.Documents.Cotizaciones
{
    /// <summary>
    /// Construye el documento PDF de una cotización.
    /// Presenta la información comercial, actividades,
    /// servicios y valores económicos.
    /// </summary>
    public class CotizacionPdfDocument : IDocument
    {
        #region Dependencias

        private readonly CotizacionPdfDto _cotizacion;

        #endregion // Fin de las dependencias.

        #region Constructor

        /// <summary>
        /// Inicializa el documento con los datos de la cotización.
        /// </summary>
        public CotizacionPdfDocument(CotizacionPdfDto cotizacion)
        {
            _cotizacion = cotizacion;
        }

        #endregion // Fin del constructor.

        #region Configuración del documento

        public DocumentMetadata GetMetadata()
        {
            return new DocumentMetadata
            {
                Title = $"Estimate {_cotizacion.Numero}",
                Author = _cotizacion.EmpresaNombre,
                Subject = _cotizacion.TituloTrabajo,
                Creator = "MVQR Systems"
            };
        }

        public DocumentSettings GetSettings()
        {
            return DocumentSettings.Default;
        }

        #endregion // Fin de la configuración del documento.

        #region Construcción del documento

        /// <summary>
        /// Construye las páginas y secciones del documento PDF.
        /// </summary>
        public void Compose(IDocumentContainer container)
        {
            container.Page(pagina =>
            {
                pagina.Size(PageSizes.A4);
                pagina.Margin(35);

                pagina.DefaultTextStyle(estilo =>
                    estilo.FontSize(PdfStyles.TamanoTexto)
                          .FontFamily(PdfStyles.FuentePrincipal));

                // Encabezado del documento.
                pagina.Header()
                    .Component(new PdfHeader(_cotizacion));

                // Contenido principal.
                pagina.Content()
                    .PaddingVertical(15)
                    .Column(columna =>
                    {
                        columna.Spacing(14);

                        columna.Item()
                            .Element(ConstruirInformacionCliente);

                        columna.Item()
                            .Element(ConstruirInformacionTrabajo);

                        columna.Item()
                            .Element(ConstruirDetalles);

                        columna.Item()
                            .Element(ConstruirResumenEconomico);

                        columna.Item()
                            .Element(ConstruirObservaciones);

                        columna.Item()
                            .Element(ConstruirAgradecimiento);
                    });

                // Pie de página.
                pagina.Footer()
                    .Component(new PdfFooter(_cotizacion.FechaEmision));
            });
        }

        #endregion // Fin de la construcción del documento.

        #region Información del cliente

        /// <summary>
        /// Construye la sección de información del cliente.
        /// </summary>
        private void ConstruirInformacionCliente(IContainer container)
        {
            container.Column(columna =>
            {
                columna.Item()
                    .Background("#E9EAED")
                    .PaddingVertical(7)
                    .PaddingHorizontal(12)
                    .Text("PREPARED FOR")
                    .FontSize(11)
                    .Bold()
                    .FontColor(PdfStyles.ColorPrimario);

                columna.Item()
                    .PaddingTop(8)
                    .PaddingHorizontal(15)
                    .Column(datos =>
                    {
                        datos.Item()
                            .Text(_cotizacion.Cliente)
                            .FontSize(14)
                            .Bold()
                            .FontColor(PdfStyles.ColorPrimario);

                        if (!string.IsNullOrWhiteSpace(_cotizacion.DireccionCliente))
                        {
                            datos.Item()
                                .PaddingTop(3)
                                .Text(_cotizacion.DireccionCliente);
                        }

                        if (!string.IsNullOrWhiteSpace(_cotizacion.IdentificacionCliente))
                        {
                            datos.Item()
                                .PaddingTop(2)
                                .Text($"ID: {_cotizacion.IdentificacionCliente}");
                        }

                        if (!string.IsNullOrWhiteSpace(_cotizacion.TelefonoCliente))
                        {
                            datos.Item()
                                .PaddingTop(2)
                                .Text($"Phone: {_cotizacion.TelefonoCliente}");
                        }

                        if (!string.IsNullOrWhiteSpace(_cotizacion.CorreoCliente))
                        {
                            datos.Item()
                                .PaddingTop(2)
                                .Text($"Email: {_cotizacion.CorreoCliente}");
                        }
                    });
            });
        }

        #endregion // Fin de la información del cliente.

        #region Información del trabajo

        /// <summary>
        /// Construye la sección con el título y duración del trabajo.
        /// </summary>
        private void ConstruirInformacionTrabajo(IContainer container)
        {
            container.Column(columna =>
            {
                columna.Item()
                    .Background("#E9EAED")
                    .PaddingVertical(7)
                    .PaddingHorizontal(12)
                    .Text("PROJECT / WORK")
                    .FontSize(11)
                    .Bold()
                    .FontColor(PdfStyles.ColorPrimario);

                columna.Item()
                    .PaddingTop(8)
                    .PaddingHorizontal(15)
                    .Text(_cotizacion.TituloTrabajo)
                    .FontSize(14)
                    .Bold()
                    .FontColor(PdfStyles.ColorPrimario);

                if (!string.IsNullOrWhiteSpace(_cotizacion.DuracionEstimada))
                {
                    columna.Item()
                        .PaddingTop(4)
                        .PaddingHorizontal(15)
                        .Text($"Estimated Duration: {_cotizacion.DuracionEstimada}");
                }

                if (_cotizacion.FechaVencimiento.HasValue)
                {
                    columna.Item()
                        .PaddingTop(3)
                        .PaddingHorizontal(15)
                        .Text($"Valid Until: {_cotizacion.FechaVencimiento.Value:MM/dd/yyyy}");
                }
            });
        }

        #endregion // Fin de la información del trabajo.

        #region Detalles de la cotización

        /// <summary>
        /// Construye el alcance del trabajo.
        /// Permite mostrar una lista sencilla o el desglose de precios.
        /// </summary>
        private void ConstruirDetalles(IContainer container)
        {
            container.Column(columna =>
            {
                // Encabezado de la sección.
                columna.Item()
                    .Background(PdfStyles.ColorPrimario)
                    .BorderLeft(5)
                    .BorderColor(PdfStyles.ColorSecundario)
                    .PaddingVertical(10)
                    .PaddingHorizontal(12)
                    .Text("SCOPE OF WORK")
                    .FontSize(12)
                    .Bold()
                    .FontColor(PdfStyles.ColorBlanco);

                if (_cotizacion.MostrarPreciosPorActividad)
                {
                    ConstruirDetallesConPrecios(columna);
                }
                else
                {
                    ConstruirDetallesComoLista(columna);
                }
            });
        }

        /// <summary>
        /// Presenta las actividades y servicios como una lista.
        /// No muestra cantidades ni precios unitarios.
        /// </summary>
        private void ConstruirDetallesComoLista(ColumnDescriptor columna)
        {
            foreach (var detalle in _cotizacion.Detalles)
            {
                columna.Item()
                    .PaddingVertical(5)
                    .BorderBottom(0.7f)
                    .BorderColor(PdfStyles.ColorBorde)
                    .PaddingHorizontal(8)
                    .Text($"- {detalle.Descripcion}")
                    .FontSize(10)
                    .FontColor("#333333");

                if (!string.IsNullOrWhiteSpace(detalle.Notas))
                {
                    columna.Item()
                        .PaddingBottom(5)
                        .PaddingHorizontal(18)
                        .Text(detalle.Notas)
                        .FontSize(8)
                        .Italic()
                        .FontColor(PdfStyles.ColorTextoSecundario);
                }
            }
        }

        /// <summary>
        /// Presenta las actividades y servicios con sus precios.
        /// </summary>
        private void ConstruirDetallesConPrecios(ColumnDescriptor columna)
        {
            columna.Item().Table(tabla =>
            {
                tabla.ColumnsDefinition(columnas =>
                {
                    columnas.RelativeColumn(4);
                    columnas.RelativeColumn(1);
                    columnas.RelativeColumn(1.5f);
                    columnas.RelativeColumn(1.5f);
                });

                // Encabezados de la tabla.
                tabla.Header(encabezado =>
                {
                    encabezado.Cell()
                        .Element(EstiloEncabezadoTabla)
                        .Text("DESCRIPTION");

                    encabezado.Cell()
                        .Element(EstiloEncabezadoTabla)
                        .AlignRight()
                        .Text("QTY");

                    encabezado.Cell()
                        .Element(EstiloEncabezadoTabla)
                        .AlignRight()
                        .Text("PRICE");

                    encabezado.Cell()
                        .Element(EstiloEncabezadoTabla)
                        .AlignRight()
                        .Text("TOTAL");
                });

                foreach (var detalle in _cotizacion.Detalles)
                {
                    tabla.Cell()
                        .Element(EstiloCeldaTabla)
                        .Column(datos =>
                        {
                            datos.Item()
                                .Text(detalle.Descripcion)
                                .FontColor(PdfStyles.ColorPrimario);

                            if (!string.IsNullOrWhiteSpace(detalle.Notas))
                            {
                                datos.Item()
                                    .PaddingTop(2)
                                    .Text(detalle.Notas)
                                    .FontSize(8)
                                    .Italic()
                                    .FontColor(PdfStyles.ColorTextoSecundario);
                            }
                        });

                    tabla.Cell()
                        .Element(EstiloCeldaTabla)
                        .AlignRight()
                        .Text(detalle.Cantidad.ToString("N2"));

                    tabla.Cell()
                        .Element(EstiloCeldaTabla)
                        .AlignRight()
                        .Text(FormatearMoneda(detalle.PrecioUnitario));

                    tabla.Cell()
                        .Element(EstiloCeldaTabla)
                        .AlignRight()
                        .Text(FormatearMoneda(detalle.Total));
                }
            });
        }

        #endregion // Fin de los detalles de la cotización.

        #region Resumen económico

        /// <summary>
        /// Construye la franja destacada del importe total.
        /// </summary>
        private void ConstruirResumenEconomico(IContainer container)
        {
            container
                .Background("#F3E7D0")
                .Row(fila =>
                {
                    // Etiqueta del importe.
                    fila.RelativeItem()
                        .PaddingVertical(14)
                        .PaddingHorizontal(15)
                        .AlignMiddle()
                        .Text("TOTAL PRICE:")
                        .FontSize(15)
                        .Bold()
                        .FontColor(PdfStyles.ColorPrimario);

                    // Importe destacado en azul navy.
                    fila.ConstantItem(190)
                        .Background(PdfStyles.ColorPrimario)
                        .BorderLeft(5)
                        .BorderColor(PdfStyles.ColorSecundario)
                        .PaddingVertical(14)
                        .PaddingHorizontal(10)
                        .AlignMiddle()
                        .AlignRight()
                        .Text(FormatearMoneda(_cotizacion.Total))
                        .FontSize(15)
                        .Bold()
                        .FontColor(PdfStyles.ColorBlanco);
                });
        }

        #endregion // Fin del resumen económico.

        #region Observaciones y condiciones

        /// <summary>
        /// Construye las observaciones y condiciones comerciales.
        /// </summary>
        private void ConstruirObservaciones(IContainer container)
        {
            container.Column(columna =>
            {
                // Observaciones.
                if (!string.IsNullOrWhiteSpace(_cotizacion.Observaciones))
                {
                    columna.Item()
                        .Row(fila =>
                        {
                            fila.ConstantItem(65)
                                .Text("NOTE:")
                                .Bold()
                                .FontColor(PdfStyles.ColorSecundario);

                            fila.RelativeItem()
                                .Text(_cotizacion.Observaciones)
                                .FontColor("#333333");
                        });
                }

                // Duración estimada del proyecto.
                if (!string.IsNullOrWhiteSpace(_cotizacion.DuracionEstimada))
                {
                    columna.Item()
                        .PaddingTop(8)
                        .Row(fila =>
                        {
                            fila.ConstantItem(125)
                                .Text("PROJECT DURATION:")
                                .Bold()
                                .FontColor(PdfStyles.ColorPrimario);

                            fila.RelativeItem()
                                .Text(_cotizacion.DuracionEstimada)
                                .FontColor("#333333");
                        });
                }

                // Condiciones comerciales.
                if (!string.IsNullOrWhiteSpace(_cotizacion.Condiciones))
                {
                    columna.Item()
                        .PaddingTop(8)
                        .Text(_cotizacion.Condiciones)
                        .FontSize(9)
                        .Italic()
                        .FontColor(PdfStyles.ColorTextoSecundario);
                }
            });
        }

        #endregion // Fin de observaciones y condiciones.

        #region Agradecimiento

        /// <summary>
        /// Construye el mensaje de cierre comercial.
        /// </summary>
        private void ConstruirAgradecimiento(IContainer container)
        {
            container
                .PaddingTop(12)
                .Row(fila =>
                {
                    fila.RelativeItem()
                        .AlignMiddle()
                        .Height(1)
                        .Background(PdfStyles.ColorSecundario);

                    fila.AutoItem()
                        .PaddingHorizontal(12)
                        .Text("THANK YOU FOR YOUR BUSINESS!")
                        .FontSize(12)
                        .Bold()
                        .FontColor(PdfStyles.ColorPrimario);

                    fila.RelativeItem()
                        .AlignMiddle()
                        .Height(1)
                        .Background(PdfStyles.ColorSecundario);
                });
        }

        #endregion // Fin del agradecimiento.

        #region Estilos de tablas

        /// <summary>
        /// Estilo de los encabezados de la tabla de precios.
        /// </summary>
        private IContainer EstiloEncabezadoTabla(IContainer container)
        {
            return container
                .Background(PdfStyles.ColorPrimario)
                .BorderBottom(1)
                .BorderColor(PdfStyles.ColorSecundario)
                .PaddingVertical(8)
                .PaddingHorizontal(6)
                .DefaultTextStyle(estilo =>
                    estilo.Bold()
                          .FontColor(PdfStyles.ColorBlanco)
                          .FontSize(8));
        }

        /// <summary>
        /// Estilo de las celdas de datos.
        /// </summary>
        private IContainer EstiloCeldaTabla(IContainer container)
        {
            return container
                .Background(PdfStyles.ColorBlanco)
                .BorderBottom(0.5f)
                .BorderColor(PdfStyles.ColorBorde)
                .PaddingVertical(8)
                .PaddingHorizontal(6);
        }

        #endregion // Fin de los estilos de tablas.

        #region Formato de valores

        /// <summary>
        /// Formatea un importe utilizando el código de moneda.
        /// </summary>
        private string FormatearMoneda(decimal valor)
        {
            return $"{_cotizacion.CodigoMoneda} {valor:N2}";
        }

        #endregion // Fin del formato de valores.
    }
}
