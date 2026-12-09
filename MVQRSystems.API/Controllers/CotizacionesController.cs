
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVQRSystems.Application.DTOs.Cotizaciones;
using MVQRSystems.Application.Interfaces;
using System.Security.Claims;

namespace MVQRSystems.API.Controllers
{
    /// <summary>
    /// Controlador para administrar las cotizaciones de cada empresa.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CotizacionesController : ControllerBase
    {
        #region Dependencias

        private readonly ICotizacionService _cotizacionService;

        #endregion // Fin de las dependencias.

        #region Constructor

        /// <summary>
        /// Inicializa el controlador de cotizaciones.
        /// </summary>
        public CotizacionesController(ICotizacionService cotizacionService)
        {
            _cotizacionService = cotizacionService;
        }

        #endregion // Fin del constructor.

        #region Consultas

        /// <summary>
        /// Obtiene todas las cotizaciones de la empresa autenticada.
        /// </summary>
        [HttpGet]
        [Authorize(Policy = "COTIZACIONES.CONSULTAR")]
        public async Task<IActionResult> ObtenerTodas(
            CancellationToken cancellationToken)
        {
            if (!TryObtenerEmpresaId(out var empresaId))
            {
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar la empresa del usuario."
                });
            }

            var cotizaciones = await _cotizacionService.ObtenerTodasAsync(
                empresaId,
                cancellationToken);

            return Ok(cotizaciones);
        }

        /// <summary>
        /// Obtiene una cotización por su identificador.
        /// </summary>
        [HttpGet("{id:int}")]
        [Authorize(Policy = "COTIZACIONES.CONSULTAR")]
        public async Task<IActionResult> ObtenerPorId(
            int id,
            CancellationToken cancellationToken)
        {
            if (!TryObtenerEmpresaId(out var empresaId))
            {
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar la empresa del usuario."
                });
            }

            var cotizacion = await _cotizacionService.ObtenerPorIdAsync(
                empresaId,
                id,
                cancellationToken);

            if (cotizacion == null)
            {
                return NotFound(new
                {
                    mensaje = "La cotización no existe."
                });
            }

            return Ok(cotizacion);
        }

        #endregion // Fin de las consultas.

        #region Registro

        /// <summary>
        /// Registra una nueva cotización.
        /// </summary>
        [HttpPost]
        [Authorize(Policy = "COTIZACIONES.GESTIONAR")]
        public async Task<IActionResult> Crear(
            [FromBody] CotizacionCrearDto dto,
            CancellationToken cancellationToken)
        {
            if (!TryObtenerEmpresaId(out var empresaId))
            {
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar la empresa del usuario."
                });
            }

            try
            {
                var cotizacion = await _cotizacionService.CrearAsync(
                    empresaId,
                    dto,
                    cancellationToken);

                return CreatedAtAction(
                    nameof(ObtenerPorId),
                    new { id = cotizacion.Id },
                    cotizacion);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        #endregion // Fin del registro.

        #region Actualización

        /// <summary>
        /// Actualiza una cotización existente.
        /// </summary>
        [HttpPut("{id:int}")]
        [Authorize(Policy = "COTIZACIONES.GESTIONAR")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] CotizacionActualizarDto dto,
            CancellationToken cancellationToken)
        {
            if (!TryObtenerEmpresaId(out var empresaId))
            {
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar la empresa del usuario."
                });
            }

            try
            {
                var cotizacion = await _cotizacionService.ActualizarAsync(
                    empresaId,
                    id,
                    dto,
                    cancellationToken);

                if (cotizacion == null)
                {
                    return NotFound(new
                    {
                        mensaje = "La cotización no existe."
                    });
                }

                return Ok(cotizacion);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        #endregion // Fin de la actualización.

        #region Anulación

        /// <summary>
        /// Anula una cotización registrando el motivo y el usuario responsable.
        /// </summary>
        [HttpPut("{id:int}/anular")]
        [Authorize(Policy = "COTIZACIONES.GESTIONAR")]
        public async Task<IActionResult> Anular(
            int id,
            [FromBody] CotizacionAnularDto dto,
            CancellationToken cancellationToken)
        {
            if (!TryObtenerEmpresaId(out var empresaId))
            {
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar la empresa del usuario."
                });
            }

            if (!TryObtenerUsuarioId(out var usuarioId))
            {
                return Unauthorized(new
                {
                    mensaje = "No se pudo identificar al usuario autenticado."
                });
            }

            try
            {
                var resultado = await _cotizacionService.AnularAsync(
                    empresaId,
                    id,
                    dto.Motivo,
                    usuarioId,
                    cancellationToken);

                if (!resultado)
                {
                    return NotFound(new
                    {
                        mensaje = "La cotización no existe."
                    });
                }

                return Ok(new
                {
                    mensaje = "La cotización fue anulada correctamente."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        #endregion // Fin de la anulación.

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

        /// <summary>
        /// Obtiene el identificador del usuario autenticado desde el JWT.
        /// </summary>
        private bool TryObtenerUsuarioId(out int usuarioId)
        {
            usuarioId = 0;

            var usuarioIdClaim =
                User.FindFirst("sub")?.Value
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return int.TryParse(usuarioIdClaim, out usuarioId)
                && usuarioId > 0;
        }

        #endregion // Fin de los métodos privados.
    }
}
