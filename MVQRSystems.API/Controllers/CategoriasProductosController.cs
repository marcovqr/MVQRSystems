
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVQRSystems.Application.DTOs.CategoriasProductos;
using MVQRSystems.Application.Interfaces;

namespace MVQRSystems.API.Controllers;

/// <summary>
/// Controlador encargado de gestionar las categorías
/// de productos de las empresas registradas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriasProductosController : ControllerBase
{
    #region Inyección de dependencias

    // Servicio encargado de administrar las categorías.
    private readonly ICategoriaProductoService _categoriaProductoService;

    /// <summary>
    /// Inicializa el controlador con el servicio de categorías.
    /// </summary>
    public CategoriasProductosController(
        ICategoriaProductoService categoriaProductoService)
    {
        _categoriaProductoService = categoriaProductoService;
    }

    #endregion // Fin de la inyección de dependencias.

    #region Crear categoría

    /// <summary>
    /// Registra una nueva categoría de productos.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "CATEGORIASPRODUCTOS.GESTIONAR")]
    public async Task<IActionResult> CrearCategoria(
        [FromBody] CategoriaProductoCrearDto solicitud,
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
            // Registra la categoría mediante el servicio.
            var resultado = await _categoriaProductoService.CrearCategoriaAsync(
                solicitud,
                empresaId,
                cancellationToken);

            // Devuelve la categoría creada y su ubicación.
            return CreatedAtAction(
                nameof(ObtenerCategoriaPorId),
                new { id = resultado.Id },
                resultado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    #endregion // Fin de la creación de categorías.

    #region Consultar categorías

    /// <summary>
    /// Obtiene todas las categorías pertenecientes a la empresa del usuario.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "CATEGORIASPRODUCTOS.CONSULTAR")]
    public async Task<IActionResult> ObtenerCategorias(
        CancellationToken cancellationToken)
    {
        // Obtiene el identificador de la empresa desde el JWT.
        if (!TryObtenerEmpresaId(out var empresaId))
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar la empresa del usuario."
            });

        // Consulta las categorías de la empresa.
        var resultado = await _categoriaProductoService.ObtenerCategoriasAsync(
            empresaId,
            cancellationToken);

        return Ok(resultado);
    }

    /// <summary>
    /// Consulta una categoría específica perteneciente a la empresa.
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize(Policy = "CATEGORIASPRODUCTOS.CONSULTAR")]
    public async Task<IActionResult> ObtenerCategoriaPorId(
        int id,
        CancellationToken cancellationToken)
    {
        // Obtiene el identificador de la empresa desde el JWT.
        if (!TryObtenerEmpresaId(out var empresaId))
            return Unauthorized(new
            {
                mensaje = "No se pudo identificar la empresa del usuario."
            });

        // Consulta la categoría solicitada.
        var resultado = await _categoriaProductoService.ObtenerCategoriaPorIdAsync(
            id,
            empresaId,
            cancellationToken);

        if (resultado == null)
            return NotFound(new
            {
                mensaje = "La categoría no existe o no pertenece a la empresa."
            });

        return Ok(resultado);
    }

    #endregion // Fin de la consulta de categorías.

    #region Actualizar categoría

    /// <summary>
    /// Actualiza la información de una categoría existente.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = "CATEGORIASPRODUCTOS.GESTIONAR")]
    public async Task<IActionResult> ActualizarCategoria(
        int id,
        [FromBody] CategoriaProductoActualizarDto solicitud,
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
            // Actualiza la categoría mediante el servicio.
            var resultado = await _categoriaProductoService.ActualizarCategoriaAsync(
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

    #endregion // Fin de la actualización de categorías.

    #region Cambiar estado de categoría

    /// <summary>
    /// Activa o desactiva una categoría existente.
    /// </summary>
    [HttpPatch("{id:int}/estado")]
    [Authorize(Policy = "CATEGORIASPRODUCTOS.GESTIONAR")]
    public async Task<IActionResult> CambiarEstadoCategoria(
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
            // Cambia el estado de la categoría.
            await _categoriaProductoService.CambiarEstadoCategoriaAsync(
                id,
                estado,
                empresaId,
                cancellationToken);

            return Ok(new
            {
                mensaje = estado
                    ? "La categoría fue activada correctamente."
                    : "La categoría fue desactivada correctamente."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    #endregion // Fin del cambio de estado de categorías.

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
