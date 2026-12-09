
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.CategoriasProductos;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Persistence;

namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa las operaciones para administrar las categorías
/// de productos de cada empresa.
/// </summary>
public class CategoriaProductoService : ICategoriaProductoService
{
    #region Inyección de dependencias

    // Contexto utilizado para acceder a la base de datos.
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Inicializa el servicio con el contexto de base de datos.
    /// </summary>
    public CategoriaProductoService(ApplicationDbContext context)
    {
        _context = context;
    }

    #endregion // Fin de la inyección de dependencias.

    #region Crear categoría

    /// <summary>
    /// Registra una nueva categoría para una empresa,
    /// verificando que su código no esté duplicado.
    /// </summary>
    public async Task<CategoriaProductoRespuestaDto> CrearCategoriaAsync(
        CategoriaProductoCrearDto solicitud,
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Verifica que la empresa exista y esté activa.
        var empresa = await _context.Empresas
            .AsNoTracking()
            .AnyAsync(e => e.Id == empresaId && e.Estado, cancellationToken);

        if (!empresa)
            throw new InvalidOperationException(
                "La empresa no existe o se encuentra inactiva.");

        // Normaliza los datos recibidos.
        var codigo = solicitud.Codigo.Trim();
        var nombre = solicitud.Nombre.Trim();

        // Verifica que el código no esté registrado en la empresa.
        var codigoExiste = await _context.CategoriasProductos
            .AnyAsync(c =>
                c.EmpresaId == empresaId &&
                c.Codigo == codigo,
                cancellationToken);

        if (codigoExiste)
            throw new InvalidOperationException(
                "Ya existe una categoría con ese código en la empresa.");

        // Construye la entidad con los datos validados.
        var categoria = new CategoriaProducto
        {
            EmpresaId = empresaId,
            Codigo = codigo,
            Nombre = nombre,
            Descripcion = solicitud.Descripcion?.Trim(),
            Notas = solicitud.Notas?.Trim(),
            Estado = true,
            FechaCreacion = DateTime.UtcNow
        };

        // Registra la nueva categoría.
        await _context.CategoriasProductos.AddAsync(
            categoria, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        // Devuelve la categoría registrada.
        return MapearRespuesta(categoria);
    }

    #endregion // Fin de la creación de categorías.

    #region Consultar categorías

    /// <summary>
    /// Obtiene todas las categorías de una empresa.
    /// </summary>
    public async Task<List<CategoriaProductoRespuestaDto>> ObtenerCategoriasAsync(
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Consulta únicamente las categorías de la empresa indicada.
        var categorias = await _context.CategoriasProductos
            .AsNoTracking()
            .Where(c => c.EmpresaId == empresaId)
            .OrderBy(c => c.Nombre)
            .ToListAsync(cancellationToken);

        // Convierte las entidades consultadas a DTO.
        return categorias.Select(MapearRespuesta).ToList();
    }

    /// <summary>
    /// Obtiene una categoría específica de una empresa.
    /// </summary>
    public async Task<CategoriaProductoRespuestaDto?> ObtenerCategoriaPorIdAsync(
        int id,
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Busca la categoría verificando su identificador y empresa.
        var categoria = await _context.CategoriasProductos
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == id && c.EmpresaId == empresaId,
                cancellationToken);

        // Devuelve null cuando no existe o no pertenece a la empresa.
        return categoria == null ? null : MapearRespuesta(categoria);
    }

    #endregion // Fin de la consulta de categorías.

    #region Actualizar categoría

    /// <summary>
    /// Actualiza los datos de una categoría existente,
    /// verificando que el código no pertenezca a otra categoría.
    /// </summary>
    public async Task<CategoriaProductoRespuestaDto> ActualizarCategoriaAsync(
        int id,
        CategoriaProductoActualizarDto solicitud,
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Busca la categoría dentro de la empresa correspondiente.
        var categoria = await _context.CategoriasProductos
            .FirstOrDefaultAsync(
                c => c.Id == id && c.EmpresaId == empresaId,
                cancellationToken);

        if (categoria == null)
            throw new InvalidOperationException(
                "La categoría no existe o no pertenece a la empresa.");

        // Normaliza el código recibido.
        var codigo = solicitud.Codigo.Trim();

        // Comprueba que el código no esté utilizado por otra categoría.
        var codigoExiste = await _context.CategoriasProductos
            .AnyAsync(c =>
                c.EmpresaId == empresaId &&
                c.Codigo == codigo &&
                c.Id != id,
                cancellationToken);

        if (codigoExiste)
            throw new InvalidOperationException(
                "Ya existe otra categoría con ese código en la empresa.");

        // Actualiza los datos permitidos de la categoría.
        categoria.Codigo = codigo;
        categoria.Nombre = solicitud.Nombre.Trim();
        categoria.Descripcion = solicitud.Descripcion?.Trim();
        categoria.Notas = solicitud.Notas?.Trim();
        categoria.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Devuelve la información actualizada.
        return MapearRespuesta(categoria);
    }

    #endregion // Fin de la actualización de categorías.

    #region Cambiar estado de categoría

    /// <summary>
    /// Activa o desactiva una categoría sin eliminarla físicamente.
    /// </summary>
    public async Task CambiarEstadoCategoriaAsync(
        int id,
        bool estado,
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Busca la categoría dentro de la empresa correspondiente.
        var categoria = await _context.CategoriasProductos
            .FirstOrDefaultAsync(
                c => c.Id == id && c.EmpresaId == empresaId,
                cancellationToken);

        if (categoria == null)
            throw new InvalidOperationException(
                "La categoría no existe o no pertenece a la empresa.");

        // Actualiza el estado y la fecha de modificación.
        categoria.Estado = estado;
        categoria.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    #endregion // Fin del cambio de estado de categorías.

    #region Mapeo de respuestas

    /// <summary>
    /// Convierte una entidad CategoriaProducto en su DTO de respuesta.
    /// </summary>
    private static CategoriaProductoRespuestaDto MapearRespuesta(
        CategoriaProducto categoria)
    {
        return new CategoriaProductoRespuestaDto
        {
            Id = categoria.Id,
            Codigo = categoria.Codigo,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            Notas = categoria.Notas,
            Estado = categoria.Estado,
            FechaCreacion = categoria.FechaCreacion,
            FechaActualizacion = categoria.FechaActualizacion
        };
    }

    #endregion // Fin del mapeo de respuestas.
}
