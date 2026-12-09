
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Application.DTOs.Productos;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Persistence;

namespace MVQRSystems.Infrastructure.Services;

/// <summary>
/// Implementa las operaciones para administrar los productos
/// del catálogo comercial de cada empresa.
/// </summary>
public class ProductoService : IProductoService
{
    #region Inyección de dependencias

    // Contexto utilizado para acceder a la base de datos.
    private readonly ApplicationDbContext _context;

    /// <summary>
    /// Inicializa el servicio con el contexto de base de datos.
    /// </summary>
    public ProductoService(ApplicationDbContext context)
    {
        _context = context;
    }

    #endregion // Fin de la inyección de dependencias.

    #region Crear producto

    /// <summary>
    /// Registra un nuevo producto verificando que la empresa
    /// y la categoría sean válidas y que el código no esté duplicado.
    /// </summary>
    public async Task<ProductoRespuestaDto> CrearProductoAsync(
        ProductoCrearDto solicitud,
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Verifica que la empresa exista y esté activa.
        var empresaExiste = await _context.Empresas
            .AsNoTracking()
            .AnyAsync(
                e => e.Id == empresaId && e.Estado,
                cancellationToken);

        if (!empresaExiste)
            throw new InvalidOperationException(
                "La empresa no existe o se encuentra inactiva.");

        // Verifica que la categoría exista, esté activa
        // y pertenezca a la misma empresa.
        var categoria = await _context.CategoriasProductos
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == solicitud.CategoriaProductoId
                     && c.EmpresaId == empresaId
                     && c.Estado,
                cancellationToken);

        if (categoria == null)
            throw new InvalidOperationException(
                "La categoría no existe, está inactiva o no pertenece a la empresa.");

        // Normaliza los datos recibidos.
        var codigo = solicitud.Codigo.Trim();

        // Verifica que el código no esté registrado en la empresa.
        var codigoExiste = await _context.Productos
            .AnyAsync(
                p => p.EmpresaId == empresaId
                     && p.Codigo == codigo,
                cancellationToken);

        if (codigoExiste)
            throw new InvalidOperationException(
                "Ya existe un producto con ese código en la empresa.");

        // Construye la entidad con los datos validados.
        var producto = new Producto
        {
            EmpresaId = empresaId,
            CategoriaProductoId = solicitud.CategoriaProductoId,
            Codigo = codigo,
            Nombre = solicitud.Nombre.Trim(),
            Descripcion = solicitud.Descripcion?.Trim(),
            UnidadMedida = solicitud.UnidadMedida.Trim(),
            PrecioVenta = solicitud.PrecioVenta,
            CostoReferencial = solicitud.CostoReferencial,
            ImagenUrl = solicitud.ImagenUrl?.Trim(),
            Notas = solicitud.Notas?.Trim(),
            Estado = true,
            FechaCreacion = DateTime.UtcNow
        };

        // Registra el nuevo producto.
        await _context.Productos.AddAsync(
            producto,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        // Devuelve el producto registrado con el nombre de su categoría.
        return MapearRespuesta(producto, categoria.Nombre);
    }

    #endregion // Fin de la creación de productos.

    #region Consultar productos

    /// <summary>
    /// Obtiene todos los productos registrados para una empresa,
    /// incluyendo el nombre de sus respectivas categorías.
    /// </summary>
    public async Task<List<ProductoRespuestaDto>> ObtenerProductosAsync(
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Consulta los productos de la empresa y obtiene
        // el nombre de su categoría mediante una proyección.
        return await _context.Productos
            .AsNoTracking()
            .Where(p => p.EmpresaId == empresaId)
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoRespuestaDto
            {
                Id = p.Id,
                CategoriaProductoId = p.CategoriaProductoId,
                NombreCategoria = p.CategoriaProducto.Nombre,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                UnidadMedida = p.UnidadMedida,
                PrecioVenta = p.PrecioVenta,
                CostoReferencial = p.CostoReferencial,
                ImagenUrl = p.ImagenUrl,
                Notas = p.Notas,
                Estado = p.Estado,
                FechaCreacion = p.FechaCreacion,
                FechaActualizacion = p.FechaActualizacion
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Obtiene un producto específico verificando que pertenezca
    /// a la empresa solicitante.
    /// </summary>
    public async Task<ProductoRespuestaDto?> ObtenerProductoPorIdAsync(
        int id,
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Consulta el producto y el nombre de su categoría.
        return await _context.Productos
            .AsNoTracking()
            .Where(p => p.Id == id && p.EmpresaId == empresaId)
            .Select(p => new ProductoRespuestaDto
            {
                Id = p.Id,
                CategoriaProductoId = p.CategoriaProductoId,
                NombreCategoria = p.CategoriaProducto.Nombre,
                Codigo = p.Codigo,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                UnidadMedida = p.UnidadMedida,
                PrecioVenta = p.PrecioVenta,
                CostoReferencial = p.CostoReferencial,
                ImagenUrl = p.ImagenUrl,
                Notas = p.Notas,
                Estado = p.Estado,
                FechaCreacion = p.FechaCreacion,
                FechaActualizacion = p.FechaActualizacion
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    #endregion // Fin de la consulta de productos.

    #region Actualizar producto

    /// <summary>
    /// Actualiza la información comercial de un producto,
    /// verificando su empresa, categoría y código.
    /// </summary>
    public async Task<ProductoRespuestaDto> ActualizarProductoAsync(
        int id,
        ProductoActualizarDto solicitud,
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Busca el producto dentro de la empresa correspondiente.
        var producto = await _context.Productos
            .FirstOrDefaultAsync(
                p => p.Id == id && p.EmpresaId == empresaId,
                cancellationToken);

        if (producto == null)
            throw new InvalidOperationException(
                "El producto no existe o no pertenece a la empresa.");

        // Verifica que la nueva categoría exista, esté activa
        // y pertenezca a la misma empresa.
        var categoria = await _context.CategoriasProductos
            .AsNoTracking()
            .FirstOrDefaultAsync(
                c => c.Id == solicitud.CategoriaProductoId
                     && c.EmpresaId == empresaId
                     && c.Estado,
                cancellationToken);

        if (categoria == null)
            throw new InvalidOperationException(
                "La categoría no existe, está inactiva o no pertenece a la empresa.");

        // Normaliza el código recibido.
        var codigo = solicitud.Codigo.Trim();

        // Comprueba que el código no esté utilizado
        // por otro producto de la misma empresa.
        var codigoExiste = await _context.Productos
            .AnyAsync(
                p => p.EmpresaId == empresaId
                     && p.Codigo == codigo
                     && p.Id != id,
                cancellationToken);

        if (codigoExiste)
            throw new InvalidOperationException(
                "Ya existe otro producto con ese código en la empresa.");

        // Actualiza los datos comerciales del producto.
        producto.CategoriaProductoId = solicitud.CategoriaProductoId;
        producto.Codigo = codigo;
        producto.Nombre = solicitud.Nombre.Trim();
        producto.Descripcion = solicitud.Descripcion?.Trim();
        producto.UnidadMedida = solicitud.UnidadMedida.Trim();
        producto.PrecioVenta = solicitud.PrecioVenta;
        producto.CostoReferencial = solicitud.CostoReferencial;
        producto.ImagenUrl = solicitud.ImagenUrl?.Trim();
        producto.Notas = solicitud.Notas?.Trim();
        producto.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Devuelve la información actualizada.
        return MapearRespuesta(producto, categoria.Nombre);
    }

    #endregion // Fin de la actualización de productos.

    #region Cambiar estado del producto

    /// <summary>
    /// Activa o desactiva un producto sin eliminarlo físicamente.
    /// </summary>
    public async Task CambiarEstadoProductoAsync(
        int id,
        bool estado,
        int empresaId,
        CancellationToken cancellationToken)
    {
        // Busca el producto dentro de la empresa correspondiente.
        var producto = await _context.Productos
            .FirstOrDefaultAsync(
                p => p.Id == id && p.EmpresaId == empresaId,
                cancellationToken);

        if (producto == null)
            throw new InvalidOperationException(
                "El producto no existe o no pertenece a la empresa.");

        // Actualiza el estado y la fecha de modificación.
        producto.Estado = estado;
        producto.FechaActualizacion = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
    }

    #endregion // Fin del cambio de estado de productos.

    #region Mapeo de respuestas

    /// <summary>
    /// Convierte una entidad Producto en su DTO de respuesta,
    /// incorporando el nombre de la categoría correspondiente.
    /// </summary>
    private static ProductoRespuestaDto MapearRespuesta(
        Producto producto,
        string nombreCategoria)
    {
        return new ProductoRespuestaDto
        {
            Id = producto.Id,
            CategoriaProductoId = producto.CategoriaProductoId,
            NombreCategoria = nombreCategoria,
            Codigo = producto.Codigo,
            Nombre = producto.Nombre,
            Descripcion = producto.Descripcion,
            UnidadMedida = producto.UnidadMedida,
            PrecioVenta = producto.PrecioVenta,
            CostoReferencial = producto.CostoReferencial,
            ImagenUrl = producto.ImagenUrl,
            Notas = producto.Notas,
            Estado = producto.Estado,
            FechaCreacion = producto.FechaCreacion,
            FechaActualizacion = producto.FechaActualizacion
        };
    }

    #endregion // Fin del mapeo de respuestas.
}

