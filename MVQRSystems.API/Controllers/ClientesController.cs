
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVQRSystems.Application.DTOs.Clientes;
using MVQRSystems.Application.Interfaces;

namespace MVQRSystems.API.Controllers;

/// <summary>
/// Controlador encargado de administrar los clientes
/// de cada empresa en MVQR Systems.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    /// <summary>
    /// Inicializa el controlador con el servicio de clientes.
    /// </summary>
    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    /// <summary>
    /// Registra un nuevo cliente para la empresa autenticada.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "CLIENTES.GESTIONAR")]
    public async Task<IActionResult> CrearCliente(
        [FromBody] ClienteCrearDto solicitud,
        CancellationToken cancellationToken)
    {
        if (!TryObtenerEmpresaId(out int empresaId))
            return Unauthorized(new { mensaje = "No se pudo identificar la empresa del usuario." });

        try
        {
            var cliente = await _clienteService.CrearClienteAsync(
                solicitud,
                empresaId,
                cancellationToken);

            return CreatedAtAction(
                nameof(ObtenerClientePorId),
                new { id = cliente.Id },
                cliente);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Consulta todos los clientes de la empresa autenticada.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "CLIENTES.CONSULTAR")]
    public async Task<IActionResult> ObtenerClientes(
        CancellationToken cancellationToken)
    {
        if (!TryObtenerEmpresaId(out int empresaId))
            return Unauthorized(new { mensaje = "No se pudo identificar la empresa del usuario." });

        var clientes = await _clienteService.ObtenerClientesAsync(
            empresaId,
            cancellationToken);

        return Ok(clientes);
    }

    /// <summary>
    /// Consulta un cliente específico de la empresa autenticada.
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize(Policy = "CLIENTES.CONSULTAR")]
    public async Task<IActionResult> ObtenerClientePorId(
        int id,
        CancellationToken cancellationToken)
    {
        if (!TryObtenerEmpresaId(out int empresaId))
            return Unauthorized(new { mensaje = "No se pudo identificar la empresa del usuario." });

        var cliente = await _clienteService.ObtenerClientePorIdAsync(
            id,
            empresaId,
            cancellationToken);

        if (cliente == null)
            return NotFound(new { mensaje = "El cliente no existe." });

        return Ok(cliente);
    }

    /// <summary>
    /// Actualiza la información de un cliente.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "CLIENTES.GESTIONAR")]
    public async Task<IActionResult> ActualizarCliente(
        int id,
        [FromBody] ClienteActualizarDto solicitud,
        CancellationToken cancellationToken)
    {
        if (!TryObtenerEmpresaId(out int empresaId))
            return Unauthorized(new { mensaje = "No se pudo identificar la empresa del usuario." });

        try
        {
            var cliente = await _clienteService.ActualizarClienteAsync(
                id,
                solicitud,
                empresaId,
                cancellationToken);

            if (cliente == null)
                return NotFound(new { mensaje = "El cliente no existe." });

            return Ok(cliente);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Activa o desactiva un cliente.
    /// </summary>
    [HttpPatch("{id:int}/estado")]
    [Authorize(Policy = "CLIENTES.GESTIONAR")]
    public async Task<IActionResult> CambiarEstadoCliente(
        int id,
        [FromBody] bool estado,
        CancellationToken cancellationToken)
    {
        if (!TryObtenerEmpresaId(out int empresaId))
            return Unauthorized(new { mensaje = "No se pudo identificar la empresa del usuario." });

        bool actualizado = await _clienteService.CambiarEstadoClienteAsync(
            id,
            estado,
            empresaId,
            cancellationToken);

        if (!actualizado)
            return NotFound(new { mensaje = "El cliente no existe." });

        return Ok(new
        {
            mensaje = estado
                ? "Cliente activado correctamente."
                : "Cliente desactivado correctamente."
        });
    }

    /// <summary>
    /// Obtiene el identificador de empresa desde el JWT.
    /// </summary>
    private bool TryObtenerEmpresaId(out int empresaId)
    {
        empresaId = 0;

        var empresaClaim = User.FindFirst("empresaId")?.Value;

        return int.TryParse(empresaClaim, out empresaId)
               && empresaId > 0;
    }
}
