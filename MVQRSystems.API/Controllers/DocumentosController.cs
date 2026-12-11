
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVQRSystems.Application.Interfaces.Documentos;
using System.Security.Claims;

namespace MVQRSystems.API.Controllers
{
    /// <summary>
    /// Controlador encargado de generar y descargar documentos PDF.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DocumentosController : ControllerBase
    {
        #region Dependencias

        /// <summary>
        /// Servicio encargado de generar los PDF de cotizaciones.
        /// </summary>
        private readonly ICotizacionPdfService _cotizacionPdfService;

        #endregion // Fin de las dependencias.

        #region Constructor

        /// <summary>
        /// Inicializa el controlador de documentos.
        /// </summary>
        /// <param name="cotizacionPdfService">
        /// Servicio generador de PDF de cotizaciones.
        /// </param>
        public DocumentosController(
            ICotizacionPdfService cotizacionPdfService)
        {
            _cotizacionPdfService = cotizacionPdfService;
        }

        #endregion // Fin del constructor.

        #region Cotizaciones PDF

        /// <summary>
        /// Genera y descarga el PDF de una cotización.
        /// </summary>
        [HttpGet("cotizaciones/{id:int}/pdf")]
        [Authorize(Policy = "COTIZACIONES.CONSULTAR")]
        public async Task<IActionResult> DescargarCotizacionPdf(
            int id,
            CancellationToken cancellationToken)
        {
            // Recuperamos la empresa desde el JWT.
            if (!TryObtenerEmpresaId(out var empresaId))
            {
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar la empresa del usuario."
                });
            }

            try
            {
                // Generamos el documento PDF de la cotización.
                var archivoPdf = await _cotizacionPdfService.GenerarPdfAsync(
                    empresaId,
                    id,
                    cancellationToken);

                // Devolvemos el archivo PDF para su descarga.
                return File(
                    archivoPdf,
                    "application/pdf",
                    $"Cotizacion_{id}.pdf");
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new
                {
                    mensaje = "La cotización no existe."
                });
            }
        }

        #endregion // Fin de las cotizaciones PDF.

        #region Métodos privados

        /// <summary>
        /// Obtiene el identificador de la empresa desde el JWT.
        /// </summary>
        private bool TryObtenerEmpresaId(out int empresaId)
        {
            empresaId = 0;

            var empresaIdClaim = User.FindFirst("empresaId")?.Value;

            return int.TryParse(empresaIdClaim, out empresaId)
                && empresaId > 0;
        }

        #endregion // Fin de los métodos privados.
    }
}
