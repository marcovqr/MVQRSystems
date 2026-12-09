
using MVQRSystems.Application.DTOs.Cotizaciones;

namespace MVQRSystems.Application.Interfaces
{
    /// <summary>
    /// Define las operaciones disponibles para administrar cotizaciones.
    /// </summary>
    public interface ICotizacionService
    {
        #region Consultas

        /// <summary>
        /// Obtiene todas las cotizaciones pertenecientes a una empresa.
        /// </summary>
        /// <param name="empresaId">Identificador de la empresa.</param>
        /// <param name="cancellationToken">Token para cancelar la operación.</param>
        /// <returns>Lista de cotizaciones.</returns>
        Task<List<CotizacionRespuestaDto>> ObtenerTodasAsync(
            int empresaId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Obtiene una cotización específica de una empresa.
        /// </summary>
        /// <param name="empresaId">Identificador de la empresa.</param>
        /// <param name="cotizacionId">Identificador de la cotización.</param>
        /// <param name="cancellationToken">Token para cancelar la operación.</param>
        /// <returns>La cotización encontrada o null.</returns>
        Task<CotizacionRespuestaDto?> ObtenerPorIdAsync(
            int empresaId,
            int cotizacionId,
            CancellationToken cancellationToken = default);

        #endregion

        #region Registro y actualización

        /// <summary>
        /// Registra una cotización con su cabecera y todos sus detalles.
        /// </summary>
        /// <param name="empresaId">Identificador de la empresa.</param>
        /// <param name="dto">Datos de la cotización que se desea registrar.</param>
        /// <param name="cancellationToken">Token para cancelar la operación.</param>
        /// <returns>La cotización registrada.</returns>
        Task<CotizacionRespuestaDto> CrearAsync(
            int empresaId,
            CotizacionCrearDto dto,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Actualiza una cotización y reemplaza sus detalles.
        /// </summary>
        /// <param name="empresaId">Identificador de la empresa.</param>
        /// <param name="cotizacionId">Identificador de la cotización.</param>
        /// <param name="dto">Nuevos datos de la cotización.</param>
        /// <param name="cancellationToken">Token para cancelar la operación.</param>
        /// <returns>La cotización actualizada o null si no existe.</returns>
        Task<CotizacionRespuestaDto?> ActualizarAsync(
            int empresaId,
            int cotizacionId,
            CotizacionActualizarDto dto,
            CancellationToken cancellationToken = default);

        #endregion

        #region Anulación

        /// <summary>
        /// Anula una cotización registrando el motivo y el usuario responsable.
        /// </summary>
        /// <param name="empresaId">Identificador de la empresa.</param>
        /// <param name="cotizacionId">Identificador de la cotización.</param>
        /// <param name="motivo">Motivo de la anulación.</param>
        /// <param name="usuarioId">Identificador del usuario que realiza la anulación.</param>
        /// <param name="cancellationToken">Token para cancelar la operación.</param>
        /// <returns>True si la cotización fue anulada correctamente.</returns>
        Task<bool> AnularAsync(
            int empresaId,
            int cotizacionId,
            string motivo,
            int usuarioId,
            CancellationToken cancellationToken = default);

        #endregion
    }
}

