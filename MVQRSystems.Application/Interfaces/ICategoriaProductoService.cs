
using MVQRSystems.Application.DTOs.CategoriasProductos;

namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones disponibles para administrar
/// las categorías de productos de una empresa.
/// </summary>
public interface ICategoriaProductoService
{
    #region Crear categoría

    /// <summary>
    /// Registra una nueva categoría para una empresa.
    /// </summary>
    Task<CategoriaProductoRespuestaDto> CrearCategoriaAsync(
        CategoriaProductoCrearDto solicitud,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion // Fin de la creación de categorías.

    #region Consultar categorías

    /// <summary>
    /// Obtiene todas las categorías registradas para una empresa.
    /// </summary>
    Task<List<CategoriaProductoRespuestaDto>> ObtenerCategoriasAsync(
        int empresaId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene una categoría específica perteneciente a una empresa.
    /// </summary>
    Task<CategoriaProductoRespuestaDto?> ObtenerCategoriaPorIdAsync(
        int id,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion // Fin de la consulta de categorías.

    #region Actualizar categoría

    /// <summary>
    /// Actualiza los datos de una categoría existente.
    /// </summary>
    Task<CategoriaProductoRespuestaDto> ActualizarCategoriaAsync(
        int id,
        CategoriaProductoActualizarDto solicitud,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion // Fin de la actualización de categorías.

    #region Cambiar estado de categoría

    /// <summary>
    /// Activa o desactiva una categoría sin eliminarla físicamente.
    /// </summary>
    Task CambiarEstadoCategoriaAsync(
        int id,
        bool estado,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion // Fin del cambio de estado de categorías.
}
