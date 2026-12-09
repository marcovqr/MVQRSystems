
using MVQRSystems.Application.DTOs.Impuestos;

namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones disponibles para administrar los impuestos.
/// </summary>
public interface IImpuestoService
{
    #region Crear impuesto

    /// <summary>
    /// Registra un nuevo impuesto para una empresa.
    /// </summary>
    /// <param name="solicitud">Datos del impuesto que se desea crear.</param>
    /// <param name="empresaId">Identificador de la empresa propietaria.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <returns>Información del impuesto creado.</returns>
    Task<ImpuestoRespuestaDto> CrearImpuestoAsync(
        ImpuestoCrearDto solicitud,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion

    #region Consultar impuestos

    /// <summary>
    /// Obtiene todos los impuestos registrados para una empresa.
    /// </summary>
    /// <param name="empresaId">Identificador de la empresa.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <returns>Lista de impuestos de la empresa.</returns>
    Task<List<ImpuestoRespuestaDto>> ObtenerImpuestosAsync(
        int empresaId,
        CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene un impuesto específico perteneciente a una empresa.
    /// </summary>
    /// <param name="id">Identificador del impuesto.</param>
    /// <param name="empresaId">Identificador de la empresa.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <returns>Información del impuesto o null si no existe.</returns>
    Task<ImpuestoRespuestaDto?> ObtenerImpuestoPorIdAsync(
        int id,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion

    #region Actualizar impuesto

    /// <summary>
    /// Actualiza la información de un impuesto existente.
    /// </summary>
    /// <param name="id">Identificador del impuesto.</param>
    /// <param name="solicitud">Nuevos datos del impuesto.</param>
    /// <param name="empresaId">Identificador de la empresa propietaria.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <returns>Información del impuesto actualizado.</returns>
    Task<ImpuestoRespuestaDto> ActualizarImpuestoAsync(
        int id,
        ImpuestoActualizarDto solicitud,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion

    #region Cambiar estado

    /// <summary>
    /// Activa o desactiva un impuesto sin eliminarlo físicamente.
    /// </summary>
    /// <param name="id">Identificador del impuesto.</param>
    /// <param name="estado">Nuevo estado del impuesto.</param>
    /// <param name="empresaId">Identificador de la empresa propietaria.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    Task CambiarEstadoImpuestoAsync(
        int id,
        bool estado,
        int empresaId,
        CancellationToken cancellationToken);

    #endregion
}
