
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.Documentos;
using MVQRSystems.Infrastructure.Documents.Cotizaciones;
using MVQRSystems.Infrastructure.Persistence;

namespace MVQRSystems.Infrastructure.Services
{
    /// <summary>
    /// Recupera los datos de una cotización y los prepara
    /// para generar su documento PDF.
    /// </summary>
    public class CotizacionPdfDataService
    {
        #region Dependencias

        /// <summary>
        /// Contexto de acceso a la base de datos.
        /// </summary>
        private readonly ApplicationDbContext _context;

        #endregion // Fin de las dependencias.

        #region Constructor

        /// <summary>
        /// Inicializa el servicio de consulta de datos para el PDF.
        /// </summary>
        /// <param name="context">Contexto de base de datos.</param>
        public CotizacionPdfDataService(ApplicationDbContext context)
        {
            _context = context;
        }

        #endregion // Fin del constructor.

        #region Consultas de cotizaciones

        /// <summary>
        /// Obtiene los datos de una cotización perteneciente a una empresa
        /// y los transforma al DTO utilizado para generar el PDF.
        /// </summary>
        /// <param name="empresaId">
        /// Identificador de la empresa propietaria de la cotización.
        /// </param>
        /// <param name="cotizacionId">
        /// Identificador de la cotización solicitada.
        /// </param>
        /// <param name="cancellationToken">
        /// Token para cancelar la operación si es necesario.
        /// </param>
        /// <returns>
        /// DTO con los datos históricos de la cotización.
        /// </returns>
        public async Task<CotizacionPdfDto> ObtenerDatosAsync(
            int empresaId,
            int cotizacionId,
            CancellationToken cancellationToken = default)
        {
            // Buscamos la cotización dentro de la empresa correspondiente.
            var cotizacion = await _context.Cotizaciones
                .AsNoTracking()
                .Where(c => c.EmpresaId == empresaId
                         && c.Id == cotizacionId)
                .Include(c => c.Detalles.Where(d => d.Estado))
                .FirstOrDefaultAsync(cancellationToken);

            // Si no existe o pertenece a otra empresa, informamos que no se encontró.
            if (cotizacion == null)
            {
                throw new KeyNotFoundException(
                    "La cotización no existe o no pertenece a la empresa solicitante.");
            }

            // Convertimos la entidad recuperada al DTO del documento PDF.
            return CotizacionPdfMapper.Mapear(cotizacion);
        }

        #endregion // Fin de las consultas de cotizaciones.
    }
}
