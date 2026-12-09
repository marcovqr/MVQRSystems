
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVQRSystems.Application.DTOs.Impuestos;
using MVQRSystems.Application.Interfaces;
using System.Security.Claims;

namespace MVQRSystems.API.Controllers;

/// <summary>
/// Expone los endpoints para administrar los impuestos.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ImpuestosController : ControllerBase
{
    private readonly IImpuestoService _impuestoService;

    /// <summary>
    /// Inicializa el controlador de impuestos.
    /// </summary>
    /// <param name="impuestoService">Servicio de administración de impuestos.</param>
    public ImpuestosController(IImpuestoService impuestoService)
    {
        _impuestoService = impuestoService;
    }

    #region Crear impuesto

    /// <summary>
    /// Registra un nuevo impuesto para la empresa autenticada.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "IMPUESTOS.GESTIONAR")]
    public async Task<IActionResult> CrearImpuesto(
        [FromBody] ImpuestoCrearDto solicitud,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirst("empresaId")?.Value, out int empresaId))
            return Unauthorized("No se pudo identificar la empresa del usuario.");

        try
        {
            var resultado = await _impuestoService.CrearImpuestoAsync(
                solicitud,
                empresaId,
                cancellationToken);

            return CreatedAtAction(
                nameof(ObtenerImpuestoPorId),
                new { id = resultado.Id },
                resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    #endregion

    #region Consultar impuestos

    /// <summary>
    /// Obtiene todos los impuestos registrados para la empresa autenticada.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "IMPUESTOS.CONSULTAR")]
    public async Task<IActionResult> ObtenerImpuestos(
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirst("empresaId")?.Value, out int empresaId))
            return Unauthorized("No se pudo identificar la empresa del usuario.");

        var resultado = await _impuestoService.ObtenerImpuestosAsync(
            empresaId,
            cancellationToken);

        return Ok(resultado);
    }

    /// <summary>
    /// Obtiene un impuesto específico de la empresa autenticada.
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize(Policy = "IMPUESTOS.CONSULTAR")]
    public async Task<IActionResult> ObtenerImpuestoPorId(
        int id,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirst("empresaId")?.Value, out int empresaId))
            return Unauthorized("No se pudo identificar la empresa del usuario.");

        var resultado = await _impuestoService.ObtenerImpuestoPorIdAsync(
            id,
            empresaId,
            cancellationToken);

        if (resultado == null)
            return NotFound("El impuesto solicitado no existe.");

        return Ok(resultado);
    }

    #endregion

    #region Actualizar impuesto

    /// <summary>
    /// Actualiza la información de un impuesto existente.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "IMPUESTOS.GESTIONAR")]
    public async Task<IActionResult> ActualizarImpuesto(
        int id,
        [FromBody] ImpuestoActualizarDto solicitud,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirst("empresaId")?.Value, out int empresaId))
            return Unauthorized("No se pudo identificar la empresa del usuario.");

        try
        {
            var resultado = await _impuestoService.ActualizarImpuestoAsync(
                id,
                solicitud,
                empresaId,
                cancellationToken);

            return Ok(resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    #endregion

    #region Cambiar estado

    /// <summary>
    /// Activa o desactiva un impuesto.
    /// </summary>
    [HttpPatch("{id:int}/estado")]
    [Authorize(Policy = "IMPUESTOS.GESTIONAR")]
    public async Task<IActionResult> CambiarEstadoImpuesto(
        int id,
        [FromBody] bool estado,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(User.FindFirst("empresaId")?.Value, out int empresaId))
            return Unauthorized("No se pudo identificar la empresa del usuario.");

        try
        {
            await _impuestoService.CambiarEstadoImpuestoAsync(
                id,
                estado,
                empresaId,
                cancellationToken);

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    #endregion
}

