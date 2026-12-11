
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.CotizacionDetalles;
using MVQRSystems.Application.DTOs.Cotizaciones;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Persistence;
using System.Data;

namespace MVQRSystems.Infrastructure.Services
{
    /// <summary>
    /// Implementa las operaciones para administrar cotizaciones.
    /// Gestiona consultas, registro, actualización y anulación,
    /// respetando el aislamiento de datos por empresa.
    /// </summary>
    public class CotizacionService : ICotizacionService
    {
        #region Dependencias

        /// <summary>
        /// Contexto de acceso a la base de datos.
        /// </summary>
        private readonly ApplicationDbContext _context;

        #endregion // Fin de las dependencias.

        #region Constructor

        /// <summary>
        /// Inicializa el servicio de cotizaciones.
        /// </summary>
        /// <param name="context">Contexto de base de datos.</param>
        public CotizacionService(ApplicationDbContext context)
        {
            _context = context;
        }

        #endregion // Fin del constructor.

        #region Consultas

        /// <summary>
        /// Obtiene todas las cotizaciones pertenecientes a una empresa.
        /// Incluye únicamente los detalles vigentes.
        /// </summary>
        public async Task<List<CotizacionRespuestaDto>> ObtenerTodasAsync(
            int empresaId,
            CancellationToken cancellationToken = default)
        {
            // Consultamos únicamente las cotizaciones de la empresa solicitante.
            var cotizaciones = await _context.Cotizaciones
                .AsNoTracking()
                .Where(c => c.EmpresaId == empresaId)
                .Include(c => c.Detalles.Where(d => d.Estado))
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync(cancellationToken);

            // Convertimos las entidades en DTO de respuesta.
            return cotizaciones.Select(c => new CotizacionRespuestaDto
            {
                Id = c.Id,
                Numero = c.Numero,
                Estado = c.Estado,

                EmpresaNombre = c.EmpresaNombre,
                EmpresaRuc = c.EmpresaRuc,
                EmpresaDireccion = c.EmpresaDireccion,
                EmpresaTelefono = c.EmpresaTelefono,
                EmpresaCorreo = c.EmpresaCorreo,
                EmpresaLogotipoUrl = c.EmpresaLogotipoUrl,

                ClienteId = c.ClienteId,
                ClienteNombre = c.ClienteNombre,
                ClienteIdentificacion = c.ClienteIdentificacion,
                ClienteDireccion = c.ClienteDireccion,
                ClienteTelefono = c.ClienteTelefono,
                ClienteCorreo = c.ClienteCorreo,

                FechaEmision = c.FechaEmision,
                FechaVencimiento = c.FechaVencimiento,
                TituloTrabajo = c.TituloTrabajo,
                DuracionEstimada = c.DuracionEstimada,
                CodigoMoneda = c.CodigoMoneda,

                Subtotal = c.Subtotal,
                Descuento = c.Descuento,
                Impuesto = c.Impuesto,
                Total = c.Total,

                Observaciones = c.Observaciones,
                Condiciones = c.Condiciones,
                Notas = c.Notas,

                MotivoAnulacion = c.MotivoAnulacion,
                FechaAnulacion = c.FechaAnulacion,
                UsuarioAnulacionId = c.UsuarioAnulacionId,

                FechaCreacion = c.FechaCreacion,
                FechaActualizacion = c.FechaActualizacion,

                // Recuperamos los detalles vigentes de la cotización.
                Detalles = c.Detalles.Select(d => new CotizacionDetalleRespuestaDto
                {
                    Id = d.Id,
                    ProductoId = d.ProductoId,
                    ImpuestoId = d.ImpuestoId,
                    TipoDetalle = d.TipoDetalle,
                    Codigo = d.Codigo,
                    Descripcion = d.Descripcion,
                    UnidadMedida = d.UnidadMedida,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    DescuentoPorcentaje = d.DescuentoPorcentaje,
                    DescuentoValor = d.DescuentoValor,
                    PorcentajeImpuesto = d.PorcentajeImpuesto,
                    ValorImpuesto = d.ValorImpuesto,
                    Subtotal = d.Subtotal,
                    Total = d.Total,
                    Notas = d.Notas
                }).ToList()
            }).ToList();
        }

        /// <summary>
        /// Obtiene una cotización específica de una empresa.
        /// Incluye únicamente los detalles vigentes.
        /// </summary>
        public async Task<CotizacionRespuestaDto?> ObtenerPorIdAsync(
            int empresaId,
            int cotizacionId,
            CancellationToken cancellationToken = default)
        {
            // Buscamos la cotización dentro de la empresa correspondiente.
            var c = await _context.Cotizaciones
                .AsNoTracking()
                .Where(x => x.EmpresaId == empresaId && x.Id == cotizacionId)
                .Include(x => x.Detalles.Where(d => d.Estado))
                .FirstOrDefaultAsync(cancellationToken);

            // Si no existe o pertenece a otra empresa, devolvemos null.
            if (c == null)
            {
                return null;
            }

            // Convertimos la entidad en DTO de respuesta.
            return new CotizacionRespuestaDto
            {
                Id = c.Id,
                Numero = c.Numero,
                Estado = c.Estado,

                EmpresaNombre = c.EmpresaNombre,
                EmpresaRuc = c.EmpresaRuc,
                EmpresaDireccion = c.EmpresaDireccion,
                EmpresaTelefono = c.EmpresaTelefono,
                EmpresaCorreo = c.EmpresaCorreo,
                EmpresaLogotipoUrl = c.EmpresaLogotipoUrl,

                ClienteId = c.ClienteId,
                ClienteNombre = c.ClienteNombre,
                ClienteIdentificacion = c.ClienteIdentificacion,
                ClienteDireccion = c.ClienteDireccion,
                ClienteTelefono = c.ClienteTelefono,
                ClienteCorreo = c.ClienteCorreo,

                FechaEmision = c.FechaEmision,
                FechaVencimiento = c.FechaVencimiento,
                TituloTrabajo = c.TituloTrabajo,
                DuracionEstimada = c.DuracionEstimada,
                CodigoMoneda = c.CodigoMoneda,

                Subtotal = c.Subtotal,
                Descuento = c.Descuento,
                Impuesto = c.Impuesto,
                Total = c.Total,

                Observaciones = c.Observaciones,
                Condiciones = c.Condiciones,
                Notas = c.Notas,

                MotivoAnulacion = c.MotivoAnulacion,
                FechaAnulacion = c.FechaAnulacion,
                UsuarioAnulacionId = c.UsuarioAnulacionId,

                FechaCreacion = c.FechaCreacion,
                FechaActualizacion = c.FechaActualizacion,

                // Recuperamos los detalles vigentes de la cotización.
                Detalles = c.Detalles.Select(d => new CotizacionDetalleRespuestaDto
                {
                    Id = d.Id,
                    ProductoId = d.ProductoId,
                    ImpuestoId = d.ImpuestoId,
                    TipoDetalle = d.TipoDetalle,
                    Codigo = d.Codigo,
                    Descripcion = d.Descripcion,
                    UnidadMedida = d.UnidadMedida,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    DescuentoPorcentaje = d.DescuentoPorcentaje,
                    DescuentoValor = d.DescuentoValor,
                    PorcentajeImpuesto = d.PorcentajeImpuesto,
                    ValorImpuesto = d.ValorImpuesto,
                    Subtotal = d.Subtotal,
                    Total = d.Total,
                    Notas = d.Notas
                }).ToList()
            };
        }

        #endregion // Fin de las consultas.

        #region Registro de cotizaciones

        /// <summary>
        /// Registra una cotización completa con su cabecera y detalles.
        /// Las actividades descriptivas no participan en los cálculos económicos.
        /// </summary>
        public async Task<CotizacionRespuestaDto> CrearAsync(
            int empresaId,
            CotizacionCrearDto dto,
            CancellationToken cancellationToken = default)
        {
            // Validamos que existan detalles.
            if (dto.Detalles == null || dto.Detalles.Count == 0)
            {
                throw new InvalidOperationException(
                    "La cotización debe contener al menos un detalle.");
            }

            // Iniciamos una transacción para proteger el número consecutivo.
            await using var transaction = await _context.Database
                .BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    cancellationToken);

            // Recuperamos la empresa y su configuración regional.
            var empresa = await _context.Empresas
                .Include(e => e.ConfiguracionRegional)
                .FirstOrDefaultAsync(
                    e => e.Id == empresaId && e.Estado,
                    cancellationToken);

            if (empresa == null)
            {
                throw new InvalidOperationException(
                    "La empresa no existe o se encuentra inactiva.");
            }

            if (empresa.ConfiguracionRegional == null)
            {
                throw new InvalidOperationException(
                    "La empresa no tiene configurada su información regional.");
            }

            // Validamos que el cliente pertenezca a la empresa.
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(
                    c => c.Id == dto.ClienteId
                      && c.EmpresaId == empresaId
                      && c.Estado,
                    cancellationToken);

            if (cliente == null)
            {
                throw new InvalidOperationException(
                    "El cliente no existe, está inactivo o no pertenece a la empresa.");
            }

            // Obtenemos la moneda configurada para la empresa.
            var codigoMoneda = empresa.ConfiguracionRegional.CodigoMoneda;

            // Recuperamos únicamente los productos solicitados.
            var productosIds = dto.Detalles
                .Where(d => d.ProductoId.HasValue)
                .Select(d => d.ProductoId!.Value)
                .Distinct()
                .ToList();

            var productos = await _context.Productos
                .Where(p => productosIds.Contains(p.Id)
                         && p.EmpresaId == empresaId
                         && p.Estado)
                .ToDictionaryAsync(p => p.Id, cancellationToken);

            if (productos.Count != productosIds.Count)
            {
                throw new InvalidOperationException(
                    "Uno o más productos no existen, están inactivos o no pertenecen a la empresa.");
            }

            // Recuperamos los impuestos solicitados.
            var impuestosIds = dto.Detalles
                .Where(d => d.ImpuestoId.HasValue)
                .Select(d => d.ImpuestoId!.Value)
                .Distinct()
                .ToList();

            var impuestos = await _context.Impuestos
                .Where(i => impuestosIds.Contains(i.Id)
                         && i.EmpresaId == empresaId
                         && i.Estado)
                .ToDictionaryAsync(i => i.Id, cancellationToken);

            if (impuestos.Count != impuestosIds.Count)
            {
                throw new InvalidOperationException(
                    "Uno o más impuestos no existen, están inactivos o no pertenecen a la empresa.");
            }

            // Preparamos los importes de los detalles.
            var detallesCalculados = new List<(
                CotizacionDetalle Entidad,
                decimal BaseIndividual,
                decimal DescuentoIndividual)>();

            foreach (var detalleDto in dto.Detalles)
            {
                // Validamos el tipo de detalle.
                var tipoDetalle = detalleDto.TipoDetalle?.Trim();

                if (tipoDetalle != "Actividad" && tipoDetalle != "Servicio")
                {
                    throw new InvalidOperationException(
                        "El tipo de detalle debe ser Actividad o Servicio.");
                }

                // Las actividades son descriptivas y no admiten valores económicos.
                bool esActividad = tipoDetalle == "Actividad";

                if (esActividad &&
                    (detalleDto.ProductoId.HasValue ||
                     detalleDto.ImpuestoId.HasValue ||
                     detalleDto.PrecioUnitario != 0 ||
                     detalleDto.DescuentoPorcentaje != 0))
                {
                    throw new InvalidOperationException(
                        "Una actividad descriptiva no puede tener producto, impuesto, precio ni descuento.");
                }

                if (detalleDto.Cantidad <= 0 ||
                    detalleDto.PrecioUnitario < 0 ||
                    detalleDto.DescuentoPorcentaje < 0 ||
                    detalleDto.DescuentoPorcentaje > 100)
                {
                    throw new InvalidOperationException(
                        "Uno de los detalles contiene cantidades, precios o descuentos inválidos.");
                }

                // Las actividades se guardan con importes en cero.
                var subtotal = esActividad
                    ? 0m
                    : Math.Round(
                        detalleDto.Cantidad * detalleDto.PrecioUnitario,
                        2,
                        MidpointRounding.AwayFromZero);

                var descuentoIndividual = esActividad
                    ? 0m
                    : Math.Round(
                        subtotal * detalleDto.DescuentoPorcentaje / 100m,
                        2,
                        MidpointRounding.AwayFromZero);

                var baseIndividual = subtotal - descuentoIndividual;

                // Recuperamos el producto cuando corresponde.
                Producto? producto = null;

                if (detalleDto.ProductoId.HasValue)
                {
                    producto = productos[detalleDto.ProductoId.Value];
                }

                // Recuperamos el impuesto cuando corresponde.
                Impuesto? impuesto = null;

                if (detalleDto.ImpuestoId.HasValue)
                {
                    impuesto = impuestos[detalleDto.ImpuestoId.Value];

                    if (impuesto.Porcentaje < 0 || impuesto.Porcentaje > 100)
                    {
                        throw new InvalidOperationException(
                            "El porcentaje del impuesto no es válido.");
                    }
                }

                // Conservamos los datos históricos del producto o concepto.
                var codigo = producto?.Codigo ?? detalleDto.Codigo;
                var descripcion = producto?.Nombre ?? detalleDto.Descripcion;
                var unidadMedida = producto?.UnidadMedida ?? detalleDto.UnidadMedida;

                var porcentajeImpuesto = esActividad
                    ? 0m
                    : impuesto?.Porcentaje ?? 0m;

                var detalle = new CotizacionDetalle
                {
                    ProductoId = esActividad ? null : producto?.Id,
                    ImpuestoId = esActividad ? null : impuesto?.Id,

                    TipoDetalle = tipoDetalle,
                    Codigo = codigo,
                    Descripcion = descripcion,
                    UnidadMedida = unidadMedida,

                    Cantidad = detalleDto.Cantidad,
                    PrecioUnitario = esActividad ? 0m : detalleDto.PrecioUnitario,

                    DescuentoPorcentaje = esActividad ? 0m : detalleDto.DescuentoPorcentaje,
                    DescuentoValor = descuentoIndividual,

                    PorcentajeImpuesto = porcentajeImpuesto,
                    ValorImpuesto = 0m,

                    Subtotal = subtotal,
                    Total = 0m,

                    Notas = detalleDto.Notas,
                    Estado = true
                };

                detallesCalculados.Add((
                    detalle,
                    baseIndividual,
                    descuentoIndividual));
            }

            // Calculamos los totales únicamente con los detalles económicos.
            var subtotalGeneral = detallesCalculados.Sum(
                d => d.Entidad.Subtotal);

            var descuentoIndividualGeneral = detallesCalculados.Sum(
                d => d.DescuentoIndividual);

            var baseGeneral = detallesCalculados.Sum(
                d => d.BaseIndividual);

            var descuentoGeneral = Math.Round(
                dto.Descuento,
                2,
                MidpointRounding.AwayFromZero);

            if (descuentoGeneral < 0 || descuentoGeneral > baseGeneral)
            {
                throw new InvalidOperationException(
                    "El descuento general no puede ser negativo ni superar el valor disponible después de los descuentos individuales.");
            }

            // Distribuimos proporcionalmente el descuento general.
            // Las actividades quedan excluidas de esta distribución.
            var detallesEconomicos = detallesCalculados
                .Where(d => d.Entidad.TipoDetalle == "Servicio")
                .ToList();

            decimal descuentoDistribuido = 0m;
            decimal impuestoGeneral = 0m;

            for (int i = 0; i < detallesEconomicos.Count; i++)
            {
                var calculado = detallesEconomicos[i];

                decimal descuentoAsignado;

                // El último detalle económico recibe el saldo restante.
                if (i == detallesEconomicos.Count - 1)
                {
                    descuentoAsignado =
                        descuentoGeneral - descuentoDistribuido;
                }
                else if (baseGeneral > 0)
                {
                    descuentoAsignado = Math.Round(
                        descuentoGeneral * calculado.BaseIndividual / baseGeneral,
                        2,
                        MidpointRounding.AwayFromZero);
                }
                else
                {
                    descuentoAsignado = 0m;
                }

                descuentoDistribuido += descuentoAsignado;

                // Calculamos la base imponible.
                var baseImponible =
                    calculado.BaseIndividual - descuentoAsignado;

                // Calculamos el impuesto individual.
                var valorImpuesto = Math.Round(
                    baseImponible *
                    calculado.Entidad.PorcentajeImpuesto / 100m,
                    2,
                    MidpointRounding.AwayFromZero);

                // Actualizamos los importes definitivos.
                calculado.Entidad.DescuentoValor =
                    calculado.DescuentoIndividual + descuentoAsignado;

                calculado.Entidad.ValorImpuesto = valorImpuesto;

                calculado.Entidad.Total =
                    baseImponible + valorImpuesto;

                impuestoGeneral += valorImpuesto;
            }

            // Calculamos los totales definitivos.
            var descuentoTotal =
                descuentoIndividualGeneral + descuentoGeneral;

            var totalGeneral =
                subtotalGeneral - descuentoTotal + impuestoGeneral;

            // Generamos el siguiente número consecutivo.
            var ultimoNumero = await _context.Cotizaciones
                .Where(c => c.EmpresaId == empresaId)
                .OrderByDescending(c => c.Numero)
                .Select(c => c.Numero)
                .FirstOrDefaultAsync(cancellationToken);

            int siguienteNumero = 1;

            if (!string.IsNullOrWhiteSpace(ultimoNumero))
            {
                var parteNumerica = ultimoNumero.Replace("COT-", "");

                if (!int.TryParse(parteNumerica, out var numeroActual))
                {
                    throw new InvalidOperationException(
                        "No fue posible determinar el último número de cotización.");
                }

                siguienteNumero = numeroActual + 1;
            }

            var numeroCotizacion = $"COT-{siguienteNumero:D6}";

            // Construimos el nombre histórico del cliente.
            var clienteNombre = cliente.TipoCliente == "PersonaJuridica"
                ? cliente.RazonSocial ?? cliente.NombreComercial ?? string.Empty
                : $"{cliente.Nombres} {cliente.Apellidos}".Trim();

            // Creamos la cabecera de la cotización.
            var cotizacion = new Cotizacion
            {
                EmpresaId = empresaId,
                ClienteId = cliente.Id,

                Numero = numeroCotizacion,
                Estado = "Borrador",

                // Copia histórica de los datos de la empresa.
                EmpresaNombre = empresa.NombreComercial,
                EmpresaRuc = empresa.Ruc,
                EmpresaDireccion = empresa.Direccion,
                EmpresaTelefono = empresa.Telefono,
                EmpresaCorreo = empresa.Correo,
                EmpresaLogotipoUrl = empresa.Logo,

                // Copia histórica de los datos del cliente.
                ClienteNombre = clienteNombre,
                ClienteIdentificacion = cliente.Identificacion,
                ClienteDireccion = cliente.Direccion,
                ClienteTelefono = cliente.Celular ?? cliente.Telefono,
                ClienteCorreo = cliente.Email,

                FechaEmision = DateTime.UtcNow,
                FechaVencimiento = dto.FechaVencimiento,
                TituloTrabajo = dto.TituloTrabajo,
                DuracionEstimada = dto.DuracionEstimada,

                CodigoMoneda = codigoMoneda,

                Subtotal = subtotalGeneral,
                Descuento = descuentoTotal,
                Impuesto = impuestoGeneral,
                Total = totalGeneral,

                Observaciones = dto.Observaciones,
                Condiciones = dto.Condiciones,
                Notas = dto.Notas,

                FechaCreacion = DateTime.UtcNow,

                Detalles = detallesCalculados
                    .Select(d => d.Entidad)
                    .ToList()
            };

            // Guardamos la cabecera y sus detalles.
            _context.Cotizaciones.Add(cotizacion);

            await _context.SaveChangesAsync(cancellationToken);

            // Confirmamos la transacción.
            await transaction.CommitAsync(cancellationToken);

            // Recuperamos la cotización registrada.
            var respuesta = await ObtenerPorIdAsync(
                empresaId,
                cotizacion.Id,
                cancellationToken);

            return respuesta ?? throw new InvalidOperationException(
                "La cotización fue registrada, pero no se pudo recuperar su información.");
        }

        #endregion // Fin del registro de cotizaciones.

        #region Actualización de cotizaciones

        /// <summary>
        /// Actualiza una cotización existente sin eliminar físicamente
        /// sus detalles anteriores.
        /// Los detalles anteriores se desactivan y se registran nuevos detalles.
        /// </summary>
        public async Task<CotizacionRespuestaDto?> ActualizarAsync(
            int empresaId,
            int cotizacionId,
            CotizacionActualizarDto dto,
            CancellationToken cancellationToken = default)
        {
            // Validamos que la cotización tenga al menos un detalle.
            if (dto.Detalles == null || dto.Detalles.Count == 0)
            {
                throw new InvalidOperationException(
                    "La cotización debe contener al menos un detalle.");
            }

            await using var transaction = await _context.Database
                .BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    cancellationToken);

            // Buscamos la cotización incluyendo todos sus detalles.
            var cotizacion = await _context.Cotizaciones
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(
                    c => c.Id == cotizacionId && c.EmpresaId == empresaId,
                    cancellationToken);

            if (cotizacion == null)
            {
                return null;
            }

            // No permitimos modificar cotizaciones anuladas.
            if (cotizacion.Estado == "Anulada")
            {
                throw new InvalidOperationException(
                    "No se puede modificar una cotización anulada.");
            }

            // No permitimos modificar cotizaciones convertidas en proyecto.
            if (cotizacion.Estado == "ConvertidaEnProyecto")
            {
                throw new InvalidOperationException(
                    "No se puede modificar una cotización convertida en proyecto.");
            }

            // Validamos el cliente seleccionado.
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(
                    c => c.Id == dto.ClienteId
                      && c.EmpresaId == empresaId
                      && c.Estado,
                    cancellationToken);

            if (cliente == null)
            {
                throw new InvalidOperationException(
                    "El cliente no existe, está inactivo o no pertenece a la empresa.");
            }

            // Recuperamos los productos solicitados.
            var productosIds = dto.Detalles
                .Where(d => d.ProductoId.HasValue)
                .Select(d => d.ProductoId!.Value)
                .Distinct()
                .ToList();

            var productos = await _context.Productos
                .Where(p => productosIds.Contains(p.Id)
                         && p.EmpresaId == empresaId
                         && p.Estado)
                .ToDictionaryAsync(p => p.Id, cancellationToken);

            if (productos.Count != productosIds.Count)
            {
                throw new InvalidOperationException(
                    "Uno o más productos no existen, están inactivos o no pertenecen a la empresa.");
            }

            // Recuperamos los impuestos solicitados.
            var impuestosIds = dto.Detalles
                .Where(d => d.ImpuestoId.HasValue)
                .Select(d => d.ImpuestoId!.Value)
                .Distinct()
                .ToList();

            var impuestos = await _context.Impuestos
                .Where(i => impuestosIds.Contains(i.Id)
                         && i.EmpresaId == empresaId
                         && i.Estado)
                .ToDictionaryAsync(i => i.Id, cancellationToken);

            if (impuestos.Count != impuestosIds.Count)
            {
                throw new InvalidOperationException(
                    "Uno o más impuestos no existen, están inactivos o no pertenecen a la empresa.");
            }

            // Preparamos los nuevos detalles y sus importes.
            var detallesCalculados = new List<(
                CotizacionDetalle Entidad,
                decimal BaseIndividual,
                decimal DescuentoIndividual)>();

            foreach (var detalleDto in dto.Detalles)
            {
                // Validamos el tipo de detalle.
                var tipoDetalle = detalleDto.TipoDetalle?.Trim();

                if (tipoDetalle != "Actividad" && tipoDetalle != "Servicio")
                {
                    throw new InvalidOperationException(
                        "El tipo de detalle debe ser Actividad o Servicio.");
                }

                // Las actividades son descriptivas y no admiten valores económicos.
                bool esActividad = tipoDetalle == "Actividad";

                if (esActividad &&
                    (detalleDto.ProductoId.HasValue ||
                     detalleDto.ImpuestoId.HasValue ||
                     detalleDto.PrecioUnitario != 0 ||
                     detalleDto.DescuentoPorcentaje != 0))
                {
                    throw new InvalidOperationException(
                        "Una actividad descriptiva no puede tener producto, impuesto, precio ni descuento.");
                }

                if (detalleDto.Cantidad <= 0 ||
                    detalleDto.PrecioUnitario < 0 ||
                    detalleDto.DescuentoPorcentaje < 0 ||
                    detalleDto.DescuentoPorcentaje > 100)
                {
                    throw new InvalidOperationException(
                        "Uno de los detalles contiene cantidades, precios o descuentos inválidos.");
                }

                // Calculamos los importes. Las actividades permanecen en cero.
                var subtotal = esActividad
                    ? 0m
                    : Math.Round(
                        detalleDto.Cantidad * detalleDto.PrecioUnitario,
                        2,
                        MidpointRounding.AwayFromZero);

                var descuentoIndividual = esActividad
                    ? 0m
                    : Math.Round(
                        subtotal * detalleDto.DescuentoPorcentaje / 100m,
                        2,
                        MidpointRounding.AwayFromZero);

                var baseIndividual = subtotal - descuentoIndividual;

                // Recuperamos el producto cuando corresponde.
                Producto? producto = null;

                if (detalleDto.ProductoId.HasValue)
                {
                    producto = productos[detalleDto.ProductoId.Value];
                }

                // Recuperamos el impuesto cuando corresponde.
                Impuesto? impuesto = null;

                if (detalleDto.ImpuestoId.HasValue)
                {
                    impuesto = impuestos[detalleDto.ImpuestoId.Value];

                    if (impuesto.Porcentaje < 0 || impuesto.Porcentaje > 100)
                    {
                        throw new InvalidOperationException(
                            "El porcentaje del impuesto no es válido.");
                    }
                }

                // Conservamos los datos históricos del producto o concepto.
                var codigo = producto?.Codigo ?? detalleDto.Codigo;
                var descripcion = producto?.Nombre ?? detalleDto.Descripcion;
                var unidadMedida = producto?.UnidadMedida ?? detalleDto.UnidadMedida;

                var porcentajeImpuesto = esActividad
                    ? 0m
                    : impuesto?.Porcentaje ?? 0m;

                var detalle = new CotizacionDetalle
                {
                    ProductoId = esActividad ? null : producto?.Id,
                    ImpuestoId = esActividad ? null : impuesto?.Id,

                    TipoDetalle = tipoDetalle,
                    Codigo = codigo,
                    Descripcion = descripcion,
                    UnidadMedida = unidadMedida,

                    Cantidad = detalleDto.Cantidad,
                    PrecioUnitario = esActividad ? 0m : detalleDto.PrecioUnitario,

                    DescuentoPorcentaje = esActividad ? 0m : detalleDto.DescuentoPorcentaje,
                    DescuentoValor = descuentoIndividual,

                    PorcentajeImpuesto = porcentajeImpuesto,
                    ValorImpuesto = 0m,

                    Subtotal = subtotal,
                    Total = 0m,

                    Notas = detalleDto.Notas,
                    Estado = true
                };

                detallesCalculados.Add((
                    detalle,
                    baseIndividual,
                    descuentoIndividual));
            }

            // Calculamos los importes generales.
            var subtotalGeneral = detallesCalculados.Sum(
                d => d.Entidad.Subtotal);

            var descuentoIndividualGeneral = detallesCalculados.Sum(
                d => d.DescuentoIndividual);

            var baseGeneral = detallesCalculados.Sum(
                d => d.BaseIndividual);

            var descuentoGeneral = Math.Round(
                dto.Descuento,
                2,
                MidpointRounding.AwayFromZero);

            if (descuentoGeneral < 0 || descuentoGeneral > baseGeneral)
            {
                throw new InvalidOperationException(
                    "El descuento general no puede ser negativo ni superar el valor disponible después de los descuentos individuales.");
            }

            // Distribuimos el descuento general únicamente entre servicios.
            var detallesEconomicos = detallesCalculados
                .Where(d => d.Entidad.TipoDetalle == "Servicio")
                .ToList();

            decimal descuentoDistribuido = 0m;
            decimal impuestoGeneral = 0m;

            for (int i = 0; i < detallesEconomicos.Count; i++)
            {
                var calculado = detallesEconomicos[i];

                decimal descuentoAsignado;

                if (i == detallesEconomicos.Count - 1)
                {
                    descuentoAsignado =
                        descuentoGeneral - descuentoDistribuido;
                }
                else if (baseGeneral > 0)
                {
                    descuentoAsignado = Math.Round(
                        descuentoGeneral * calculado.BaseIndividual / baseGeneral,
                        2,
                        MidpointRounding.AwayFromZero);
                }
                else
                {
                    descuentoAsignado = 0m;
                }

                descuentoDistribuido += descuentoAsignado;

                var baseImponible =
                    calculado.BaseIndividual - descuentoAsignado;

                var valorImpuesto = Math.Round(
                    baseImponible *
                    calculado.Entidad.PorcentajeImpuesto / 100m,
                    2,
                    MidpointRounding.AwayFromZero);

                calculado.Entidad.DescuentoValor =
                    calculado.DescuentoIndividual + descuentoAsignado;

                calculado.Entidad.ValorImpuesto = valorImpuesto;

                calculado.Entidad.Total =
                    baseImponible + valorImpuesto;

                impuestoGeneral += valorImpuesto;
            }

            // Calculamos los totales definitivos.
            var descuentoTotal =
                descuentoIndividualGeneral + descuentoGeneral;

            var totalGeneral =
                subtotalGeneral - descuentoTotal + impuestoGeneral;

            // Actualizamos los datos históricos del cliente.
            var clienteNombre = cliente.TipoCliente == "PersonaJuridica"
                ? cliente.RazonSocial ?? cliente.NombreComercial ?? string.Empty
                : $"{cliente.Nombres} {cliente.Apellidos}".Trim();

            cotizacion.ClienteId = cliente.Id;
            cotizacion.ClienteNombre = clienteNombre;
            cotizacion.ClienteIdentificacion = cliente.Identificacion;
            cotizacion.ClienteDireccion = cliente.Direccion;
            cotizacion.ClienteTelefono = cliente.Celular ?? cliente.Telefono;
            cotizacion.ClienteCorreo = cliente.Email;

            // Actualizamos los datos generales y los importes de la cotización.
            cotizacion.FechaVencimiento = dto.FechaVencimiento;
            cotizacion.TituloTrabajo = dto.TituloTrabajo;
            cotizacion.DuracionEstimada = dto.DuracionEstimada;

            cotizacion.Subtotal = subtotalGeneral;
            cotizacion.Descuento = descuentoTotal;
            cotizacion.Impuesto = impuestoGeneral;
            cotizacion.Total = totalGeneral;

            cotizacion.Observaciones = dto.Observaciones;
            cotizacion.Condiciones = dto.Condiciones;
            cotizacion.Notas = dto.Notas;

            cotizacion.FechaActualizacion = DateTime.UtcNow;

            // Desactivamos los detalles anteriores sin eliminarlos.
            foreach (var detalleAnterior in cotizacion.Detalles)
            {
                if (detalleAnterior.Estado)
                {
                    detalleAnterior.Estado = false;
                }
            }

            // Agregamos los nuevos detalles activos.
            foreach (var detalleNuevo in detallesCalculados)
            {
                cotizacion.Detalles.Add(detalleNuevo.Entidad);
            }

            // Guardamos los cambios.
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            // Recuperamos la cotización actualizada.
            var respuesta = await ObtenerPorIdAsync(
                empresaId,
                cotizacionId,
                cancellationToken);

            return respuesta ?? throw new InvalidOperationException(
                "La cotización fue actualizada, pero no se pudo recuperar su información.");
        }

        #endregion // Fin de la actualización de cotizaciones.

        #region Anulación de cotizaciones

        /// <summary>
        /// Anula una cotización registrando el motivo, la fecha
        /// y el usuario responsable de la operación.
        /// </summary>
        public async Task<bool> AnularAsync(
            int empresaId,
            int cotizacionId,
            string motivo,
            int usuarioId,
            CancellationToken cancellationToken = default)
        {
            // Validamos que se haya ingresado un motivo.
            if (string.IsNullOrWhiteSpace(motivo))
            {
                throw new InvalidOperationException(
                    "Debe ingresar el motivo de la anulación.");
            }

            motivo = motivo.Trim();

            if (motivo.Length > 500)
            {
                throw new InvalidOperationException(
                    "El motivo de anulación no puede superar los 500 caracteres.");
            }

            // Buscamos la cotización dentro de la empresa correspondiente.
            var cotizacion = await _context.Cotizaciones
                .FirstOrDefaultAsync(
                    c => c.Id == cotizacionId && c.EmpresaId == empresaId,
                    cancellationToken);

            if (cotizacion == null)
            {
                return false;
            }

            // Validamos que no esté anulada.
            if (cotizacion.Estado == "Anulada")
            {
                throw new InvalidOperationException(
                    "La cotización ya se encuentra anulada.");
            }

            // Validamos que no esté convertida en proyecto.
            if (cotizacion.Estado == "ConvertidaEnProyecto")
            {
                throw new InvalidOperationException(
                    "No se puede anular una cotización convertida en proyecto.");
            }

            // Registramos la anulación.
            cotizacion.Estado = "Anulada";
            cotizacion.MotivoAnulacion = motivo;
            cotizacion.FechaAnulacion = DateTime.UtcNow;
            cotizacion.UsuarioAnulacionId = usuarioId;
            cotizacion.FechaActualizacion = DateTime.UtcNow;

            // Guardamos los cambios.
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        #endregion // Fin de la anulación de cotizaciones.
    }
}
