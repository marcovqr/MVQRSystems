
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.Impuestos;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Persistence;

namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa las operaciones de administración de impuestos.
/// </summary>
public class ImpuestoService : IImpuestoService
{
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Inicializa el servicio de impuestos.
    /// </summary>
    /// <param name="context">Contexto de acceso a la base de datos.</param>
    public ImpuestoService(ApplicationDbContext context)
    {
        _context = context;
    }

    #region Crear impuesto

    /// <summary>
    /// Registra un nuevo impuesto para una empresa.
    /// </summary>
    public async Task<ImpuestoRespuestaDto> CrearImpuestoAsync(
        ImpuestoCrearDto solicitud,
        int empresaId,
        CancellationToken cancellationToken)
    {
        var empresaExiste = await _context.Empresas
            .AnyAsync(e => e.Id == empresaId && e.Estado, cancellationToken);

        if (!empresaExiste)
            throw new InvalidOperationException("La empresa no existe o está inactiva.");

        string codigo = solicitud.Codigo.Trim();

        bool codigoExiste = await _context.Impuestos
            .AnyAsync(i => i.EmpresaId == empresaId &&
                           i.Codigo == codigo,
                cancellationToken);

        if (codigoExiste)
            throw new InvalidOperationException("Ya existe un impuesto con ese código en la empresa.");

        if (solicitud.Porcentaje < 0 || solicitud.Porcentaje > 100)
            throw new InvalidOperationException("El porcentaje debe estar entre 0 y 100.");

        var impuesto = new Impuesto
        {
            EmpresaId = empresaId,
            Codigo = codigo,
            Nombre = solicitud.Nombre.Trim(),
            Porcentaje = solicitud.Porcentaje,
            Descripcion = solicitud.Descripcion?.Trim(),
            Notas = solicitud.Notas?.Trim(),
            Estado = true,
            FechaCreacion = DateTime.UtcNow
        };

        _context.Impuestos.Add(impuesto);

        await _context.SaveChangesAsync(cancellationToken);

        return MapearRespuesta(impuesto);
    }

    #endregion

    #region Consultar impuestos

    /// <summary>
    /// Obtiene todos los impuestos registrados para una empresa.
    /// </summary>
    public async Task<List<ImpuestoRespuestaDto>> ObtenerImpuestosAsync(
        int empresaId,
        CancellationToken cancellationToken)
    {
        return await _context.Impuestos
            .AsNoTracking()
            .Where(i => i.EmpresaId == empresaId)
            .OrderBy(i => i.Nombre)
            .Select(i => new ImpuestoRespuestaDto
            {
                Id = i.Id,
                Codigo = i.Codigo,
                Nombre = i.Nombre,
                Porcentaje = i.Porcentaje,
                Descripcion = i.Descripcion,
                Notas = i.Notas,
                Estado = i.Estado,
                FechaCreacion = i.FechaCreacion,
                FechaActualizacion = i.FechaActualizacion
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Obtiene un impuesto específico perteneciente a una empresa.
    /// </summary>
    public async Task<ImpuestoRespuestaDto?> ObtenerImpuestoPorIdAsync(
        int id,
        int empresaId,
        CancellationToken cancellationToken)
    {
        var impuesto = await _context.Impuestos
            .AsNoTracking()
            .FirstOrDefaultAsync(
                i => i.Id == id && i.EmpresaId == empresaId,
                cancellationToken);

        return impuesto == null ? null : MapearRespuesta(impuesto);
    }

    #endregion

    #region Actualizar impuesto

    /// <summary>
    /// Actualiza la información de un impuesto existente.
    /// </summary>
    public async Task<ImpuestoRespuestaDto> ActualizarImpuestoAsync(
        int id,
        ImpuestoActualizarDto solicitud,
        int empresaId,
        CancellationToken cancellationToken)
    {
        var impuesto = await _context.Impuestos
            .FirstOrDefaultAsync(
                i => i.Id == id && i.EmpresaId == empresaId,
                cancellationToken);

        if (impuesto == null)
            throw new InvalidOperationException("El impuesto no existe.");

        string codigo = solicitud.Codigo.Trim();

        bool codigoExiste = await _context.Impuestos
            .AnyAsync(i => i.EmpresaId == empresaId &&
                           i.Codigo == codigo &&
                           i.Id != id,
                cancellationToken);

        if (codigoExiste)
            throw new InvalidOperationException("Ya existe otro impuesto con ese código en la empresa.");

        if (solicitud.Porcentaje < 0 || solicitud.Porcentaje > 100)
            throw new InvalidOperationException("El porcentaje debe estar entre 0 y 100.");

        impuesto.Codigo = codigo;
        impuesto.Nombre = solicitud.Nombre.Trim();
        impuesto.Porcentaje = solicitud.Porcentaje;
        impuesto.Descripcion = solicitud.Descripcion?.Trim();
        impuesto.Notas = solicitud.Notas?.Trim();
        impuesto.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return MapearRespuesta(impuesto);
    }

    #endregion

    #region Cambiar estado

    /// <summary>
    /// Activa o desactiva un impuesto sin eliminarlo físicamente.
    /// </summary>
    public async Task CambiarEstadoImpuestoAsync(
        int id,
        bool estado,
        int empresaId,
        CancellationToken cancellationToken)
    {
        var impuesto = await _context.Impuestos
            .FirstOrDefaultAsync(
                i => i.Id == id && i.EmpresaId == empresaId,
                cancellationToken);

        if (impuesto == null)
            throw new InvalidOperationException("El impuesto no existe.");

        impuesto.Estado = estado;
        impuesto.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Mapeo de respuestas

    /// <summary>
    /// Convierte una entidad Impuesto en su DTO de respuesta.
    /// </summary>
    private static ImpuestoRespuestaDto MapearRespuesta(Impuesto impuesto)
    {
        return new ImpuestoRespuestaDto
        {
            Id = impuesto.Id,
            Codigo = impuesto.Codigo,
            Nombre = impuesto.Nombre,
            Porcentaje = impuesto.Porcentaje,
            Descripcion = impuesto.Descripcion,
            Notas = impuesto.Notas,
            Estado = impuesto.Estado,
            FechaCreacion = impuesto.FechaCreacion,
            FechaActualizacion = impuesto.FechaActualizacion
        };
    }

    #endregion
}
