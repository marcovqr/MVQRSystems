
using MVQRSystems.Application.DTOs.Clientes;

namespace MVQRSystems.Application.Interfaces;

/// <summary>
/// Define las operaciones disponibles para administrar
/// los clientes de una empresa en MVQR Systems.
/// </summary>
public interface IClienteService
{
    /// <summary>
    /// Registra un nuevo cliente para una empresa.
    /// </summary>
    /// <param name="solicitud">
    /// Información del cliente que se desea registrar.
    /// </param>
    /// <param name="empresaId">
    /// Identificador de la empresa obtenido del usuario autenticado.
    /// </param>
    /// <param name="cancellationToken">
    /// Permite cancelar la operación.
    /// </param>
    /// <returns>
    /// Información del cliente registrado.
    /// </returns>
    Task<ClienteRespuestaDto> CrearClienteAsync(
        ClienteCrearDto solicitud,
        int empresaId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Consulta todos los clientes de una empresa.
    /// </summary>
    /// <param name="empresaId">
    /// Identificador de la empresa autenticada.
    /// </param>
    /// <param name="cancellationToken">
    /// Permite cancelar la operación.
    /// </param>
    /// <returns>
    /// Lista de clientes registrados en la empresa.
    /// </returns>
    Task<IReadOnlyList<ClienteRespuestaDto>> ObtenerClientesAsync(
        int empresaId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Consulta un cliente específico perteneciente a una empresa.
    /// </summary>
    /// <param name="id">Identificador del cliente.</param>
    /// <param name="empresaId">Identificador de la empresa autenticada.</param>
    /// <param name="cancellationToken">Permite cancelar la operación.</param>
    /// <returns>
    /// Información del cliente o null si no existe.
    /// </returns>
    Task<ClienteRespuestaDto?> ObtenerClientePorIdAsync(
        int id,
        int empresaId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza la información de un cliente.
    /// </summary>
    /// <param name="id">Identificador del cliente.</param>
    /// <param name="solicitud">Información actualizada del cliente.</param>
    /// <param name="empresaId">Identificador de la empresa autenticada.</param>
    /// <param name="cancellationToken">Permite cancelar la operación.</param>
    /// <returns>
    /// Información actualizada o null si el cliente no existe.
    /// </returns>
    Task<ClienteRespuestaDto?> ActualizarClienteAsync(
        int id,
        ClienteActualizarDto solicitud,
        int empresaId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cambia el estado de un cliente.
    /// Permite activarlo o desactivarlo.
    /// </summary>
    /// <param name="id">Identificador del cliente.</param>
    /// <param name="estado">Nuevo estado del cliente.</param>
    /// <param name="empresaId">Identificador de la empresa autenticada.</param>
    /// <param name="cancellationToken">Permite cancelar la operación.</param>
    /// <returns>
    /// True si se modificó el estado; false si el cliente no existe.
    /// </returns>
    Task<bool> CambiarEstadoClienteAsync(
        int id,
        bool estado,
        int empresaId,
        CancellationToken cancellationToken = default);
}

