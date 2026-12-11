
using MVQRSystems.Application.DTOs.Documentos;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Documents.Cotizaciones
{
    /// <summary>
    /// Convierte los datos de una entidad Cotizacion
    /// al DTO utilizado para generar su documento PDF.
    /// </summary>
    public static class CotizacionPdfMapper
    {
        #region Conversión de cotizaciones

        /// <summary>
        /// Convierte una cotización y sus detalles vigentes
        /// en el DTO utilizado por el documento PDF.
        /// </summary>
        /// <param name="cotizacion">
        /// Entidad de cotización recuperada de la base de datos.
        /// </param>
        /// <param name="mostrarPreciosPorActividad">
        /// Indica si se mostrarán cantidades y precios unitarios.
        /// Por defecto solamente se muestran los importes totales.
        /// </param>
        /// <returns>
        /// DTO con la información histórica de la cotización.
        /// </returns>
        public static CotizacionPdfDto Mapear(
            Cotizacion cotizacion,
            bool mostrarPreciosPorActividad = false)
        {
            return new CotizacionPdfDto
            {
                #region Información general

                Id = cotizacion.Id,
                Numero = cotizacion.Numero,
                FechaEmision = cotizacion.FechaEmision,
                FechaVencimiento = cotizacion.FechaVencimiento,
                TituloTrabajo = cotizacion.TituloTrabajo,
                DuracionEstimada = cotizacion.DuracionEstimada,
                CodigoMoneda = cotizacion.CodigoMoneda,

                MostrarPreciosPorActividad = mostrarPreciosPorActividad,

                #endregion // Fin de la información general.

                #region Información de la empresa

                EmpresaNombre = cotizacion.EmpresaNombre,
                EmpresaRuc = cotizacion.EmpresaRuc,
                EmpresaDireccion = cotizacion.EmpresaDireccion,
                EmpresaTelefono = cotizacion.EmpresaTelefono,
                EmpresaCorreo = cotizacion.EmpresaCorreo,
                EmpresaLogotipoUrl = cotizacion.EmpresaLogotipoUrl,

                #endregion // Fin de la información de la empresa.

                #region Información del cliente

                Cliente = cotizacion.ClienteNombre,
                IdentificacionCliente = cotizacion.ClienteIdentificacion,
                DireccionCliente = cotizacion.ClienteDireccion,
                TelefonoCliente = cotizacion.ClienteTelefono,
                CorreoCliente = cotizacion.ClienteCorreo,

                #endregion // Fin de la información del cliente.

                #region Información económica

                Subtotal = cotizacion.Subtotal,
                Descuento = cotizacion.Descuento,
                Impuesto = cotizacion.Impuesto,
                Total = cotizacion.Total,

                #endregion // Fin de la información económica.

                #region Observaciones y condiciones

                Observaciones = cotizacion.Observaciones,
                Condiciones = cotizacion.Condiciones,

                #endregion // Fin de observaciones y condiciones.

                #region Detalles de la cotización

                // Incluimos únicamente los detalles que están vigentes.
                Detalles = cotizacion.Detalles
                    .Where(d => d.Estado)
                    .Select(d => new CotizacionPdfDetalleDto
                    {
                        TipoDetalle = d.TipoDetalle,
                        Codigo = d.Codigo,
                        Descripcion = d.Descripcion,
                        Cantidad = d.Cantidad,
                        UnidadMedida = d.UnidadMedida,
                        PrecioUnitario = d.PrecioUnitario,
                        DescuentoPorcentaje = d.DescuentoPorcentaje,
                        DescuentoValor = d.DescuentoValor,
                        PorcentajeImpuesto = d.PorcentajeImpuesto,
                        ValorImpuesto = d.ValorImpuesto,
                        Subtotal = d.Subtotal,
                        Total = d.Total,
                        Notas = d.Notas
                    })
                    .ToList()

                #endregion // Fin de los detalles de la cotización.
            };
        }

        #endregion // Fin de la conversión de cotizaciones.
    }
}
