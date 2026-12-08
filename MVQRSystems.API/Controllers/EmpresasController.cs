
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.Empresas;
using MVQRSystems.Application.Interfaces;
// Permite utilizar los atributos de autorización para proteger los endpoints de la API.
using Microsoft.AspNetCore.Authorization;

namespace MVQRSystems.API.Controllers;

/// <summary>
/// Controlador encargado de administrar las operaciones
/// relacionadas con el registro inicial de empresas.
/// </summary>
[ApiController]
[Route("api/empresas")]
public class EmpresasController : ControllerBase
{
    private readonly IEmpresaService _empresaService;
    private readonly ILogger<EmpresasController> _logger;

    /// <summary>
    /// Inicializa el controlador mediante inyección de dependencias.
    /// </summary>
    public EmpresasController(
        IEmpresaService empresaService,
        ILogger<EmpresasController> logger)
    {
        _empresaService = empresaService;
        _logger = logger;
    }

    /// <summary>
    /// Registra la empresa y su configuración regional.
    /// </summary>
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [HttpPost("registro-inicial")]
    public async Task<IActionResult> RegistrarEmpresaInicial(
        [FromBody] EmpresaRegistroInicialDto solicitud,
        CancellationToken cancellationToken)
    {
        try
        {
            int empresaId = await _empresaService.RegistrarEmpresaInicialAsync(
                solicitud,
                cancellationToken);

            return Created(
                $"/api/empresas/{empresaId}",
                new
                {
                    Id = empresaId,
                    Mensaje = "La empresa se registró correctamente."
                });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                Mensaje = ex.Message
            });
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(
                ex,
                "Error al guardar el registro inicial de la empresa.");

            return Conflict(new
            {
                Mensaje = "No fue posible completar el registro. " +
                          "Verifique si la empresa ya está registrada."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error inesperado al registrar la empresa.");

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    Mensaje = "Ocurrió un error interno al registrar la empresa."
                });
        }
    }

    /// <summary>
    /// Consulta la información de la empresa registrada,
    /// incluyendo su configuración regional.
    /// </summary>
    /// <param name="cancellationToken">
    /// Permite cancelar la solicitud.
    /// </param>
    /// <returns>
    /// Información de la empresa o respuesta 404 si no existe.
    /// </returns>
    // ======================================================
    // CONSULTAR EMPRESAS 
    // Requiere un usuario autenticado mediante JWT.
    // ======================================================
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ObtenerEmpresa(
        CancellationToken cancellationToken)
    {
        var empresa = await _empresaService.ObtenerEmpresaAsync(
            cancellationToken);

        if (empresa == null)
        {
            return NotFound(new
            {
                Mensaje = "No existe una empresa registrada."
            });
        }

        return Ok(empresa);
    }

}
