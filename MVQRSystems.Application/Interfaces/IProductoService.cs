
using MVQRSystems.Application.DTOs.Productos;

namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones disponibles para administrar
/// los productos del catálogo comercial de una empresa.
/// </summary>
public interface IProductoService
{
    #region Crear producto

    /// <summary>
    /// Registra un nuevo producto en el catálogo de una empresa.
    /// </summary>
    Task<ProductoRespuestaDto> CrearProductoAsync(
        ProductoCrearDto solicitud,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion // Fin de la creación de productos.

    #region Consultar productos

    /// <summary>
    /// Obtiene todos los productos registrados para una empresa.
    /// </summary>
    Task<List<ProductoRespuestaDto>> ObtenerProductosAsync(
        int empresaId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un producto específico perteneciente a una empresa.
    /// </summary>
    Task<ProductoRespuestaDto?> ObtenerProductoPorIdAsync(
        int id,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion // Fin de la consulta de productos.

    #region Actualizar producto

    /// <summary>
    /// Actualiza la información comercial de un producto existente.
    /// </summary>
    Task<ProductoRespuestaDto> ActualizarProductoAsync(
        int id,
        ProductoActualizarDto solicitud,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion // Fin de la actualización de productos.

    #region Cambiar estado del producto

    /// <summary>
    /// Activa o desactiva un producto sin eliminarlo físicamente.
    /// </summary>
    Task CambiarEstadoProductoAsync(
        int id,
        bool estado,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion // Fin del cambio de estado de productos.
}
