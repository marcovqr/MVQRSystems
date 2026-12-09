
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVQRSystems.Application.DTOs.Productos;
using MVQRSystems.Application.Interfaces;

namespace MVQRSystems.API.Controllers;

/// <summary>
/// Controlador encargado de gestionar los productos
/// del catálogo comercial de las empresas registradas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductosController : ControllerBase
{
    #region Inyección de dependencias

    // Servicio encargado de administrar los productos.
    private readonly IProductoService _productoService;

    /// <summary>
    /// Inicializa el controlador con el servicio de productos.
    /// </summary>
    public ProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    #endregion // Fin de la inyección de dependencias.

    #region Crear producto

    /// <summary>
    /// Registra un nuevo producto en el catálogo comercial.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "PRODUCTOS.GESTIONAR")]
    public async Task<IActionResult> CrearProducto(
        [FromBody] ProductoCrearDto solicitud,
        CancellationToken cancellationToken)
    {
        // Obtiene el identificador de la empresa desde el JWT.
        if (!TryObtenerEmpresaId(out var empresaId))
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar la empresa del usuario."
            });

        try
        {
            // Registra el producto mediante el servicio.
            var resultado = await _productoService.CrearProductoAsync(
                solicitud,
                empresaId,
                cancellationToken);

            // Devuelve el producto creado y su ubicación.
            return CreatedAtAction(
                nameof(ObtenerProductoPorId),
                new { id = resultado.Id },
                resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    #endregion // Fin de la creación de productos.

    #region Consultar productos

    /// <summary>
    /// Obtiene todos los productos pertenecientes a la empresa del usuario.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "PRODUCTOS.CONSULTAR")]
    public async Task<IActionResult> ObtenerProductos(
        CancellationToken cancellationToken)
    {
        // Obtiene el identificador de la empresa desde el JWT.
        if (!TryObtenerEmpresaId(out var empresaId))
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar la empresa del usuario."
            });

        // Consulta los productos de la empresa.
        var resultado = await _productoService.ObtenerProductosAsync(
            empresaId,
            cancellationToken);

        return Ok(resultado);
    }

    /// <summary>
    /// Consulta un producto específico perteneciente a la empresa.
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize(Policy = "PRODUCTOS.CONSULTAR")]
    public async Task<IActionResult> ObtenerProductoPorId(
        int id,
        CancellationToken cancellationToken)
    {
        // Obtiene el identificador de la empresa desde el JWT.
        if (!TryObtenerEmpresaId(out var empresaId))
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar la empresa del usuario."
            });

        // Consulta el producto solicitado.
        var resultado = await _productoService.ObtenerProductoPorIdAsync(
            id,
            empresaId,
            cancellationToken);

        if (resultado == null)
            return NotFound(new
            {
                mensaje = "El producto no existe o no pertenece a la empresa."
            });

        return Ok(resultado);
    }

    #endregion // Fin de la consulta de productos.

    #region Actualizar producto

    /// <summary>
    /// Actualiza la información comercial de un producto existente.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "PRODUCTOS.GESTIONAR")]
    public async Task<IActionResult> ActualizarProducto(
        int id,
        [FromBody] ProductoActualizarDto solicitud,
        CancellationToken cancellationToken)
    {
        // Obtiene el identificador de la empresa desde el JWT.
        if (!TryObtenerEmpresaId(out var empresaId))
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar la empresa del usuario."
            });

        try
        {
            // Actualiza el producto mediante el servicio.
            var resultado = await _productoService.ActualizarProductoAsync(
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

    #endregion // Fin de la actualización de productos.

    #region Cambiar estado del producto

    /// <summary>
    /// Activa o desactiva un producto existente.
    /// </summary>
    [HttpPatch("{id:int}/estado")]
    [Authorize(Policy = "PRODUCTOS.GESTIONAR")]
    public async Task<IActionResult> CambiarEstadoProducto(
        int id,
        [FromBody] bool estado,
        CancellationToken cancellationToken)
    {
        // Obtiene el identificador de la empresa desde el JWT.
        if (!TryObtenerEmpresaId(out var empresaId))
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar la empresa del usuario."
            });

        try
        {
            // Cambia el estado del producto.
            await _productoService.CambiarEstadoProductoAsync(
                id,
                estado,
                empresaId,
                cancellationToken);

            return Ok(new
            {
                mensaje = estado
                    ? "El producto fue activado correctamente."
                    : "El producto fue desactivado correctamente."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    #endregion // Fin del cambio de estado de productos.

    #region Obtener empresa desde el token

    /// <summary>
    /// Obtiene el identificador de empresa contenido en los claims del JWT.
    /// </summary>
    private bool TryObtenerEmpresaId(out int empresaId)
    {
        // Recupera el claim empresaId del usuario autenticado.
        var empresaClaim = User.FindFirst("empresaId")?.Value;

        // Valida que el identificador sea un número positivo.
        return int.TryParse(empresaClaim, out empresaId)
               && empresaId > 0;
    }

    #endregion // Fin de la obtención de empresa desde el token.
}
