
using Microsoft.EntityFrameworkCore;
using MVQRSystems.Domain.Entities;
using MVQRSystems.Infrastructure.Configurations;


namespace MVQRSystems.Infrastructure.Persistence;

/// <summary>
/// Contexto principal de acceso a datos de MVQR Systems.
/// Administra la conexión entre la aplicación y SQL Server.
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Inicializa el contexto de base de datos.
    /// </summary>
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // ======================================================
    // ENTIDADES PRINCIPALES
    // ======================================================

    /// <summary>
    /// Empresas registradas en el sistema.
    /// </summary>
    public DbSet<Empresa> Empresas => Set<Empresa>();
    /// <summary>
    /// Clientes registrados en el sistema.
    /// </summary>
    public DbSet<Cliente> Clientes => Set<Cliente>();
    /// <summary>
    /// Configuraciones regionales de las empresas.
    /// </summary>
    public DbSet<ConfiguracionRegional> ConfiguracionesRegionales
        => Set<ConfiguracionRegional>();

    /// <summary>
    /// Usuarios registrados en el sistema.
    /// </summary>
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    // ======================================================
    // ROLES Y PERMISOS
    // ======================================================

    /// <summary>
    /// Roles personalizados de cada empresa.
    /// </summary>
    public DbSet<Rol> Roles => Set<Rol>();

    /// <summary>
    /// Catálogo general de permisos del sistema.
    /// </summary>
    public DbSet<Permiso> Permisos => Set<Permiso>();

    /// <summary>
    /// Relación entre usuarios y roles.
    /// </summary>
    public DbSet<UsuarioRol> UsuarioRoles => Set<UsuarioRol>();

    /// <summary>
    /// Relación entre roles y permisos.
    /// </summary>
    public DbSet<RolPermiso> RolPermisos => Set<RolPermiso>();
    // Permite consultar y gestionar las categorías de productos.
    public DbSet<CategoriaProducto> CategoriasProductos => Set<CategoriaProducto>();

    // Permite consultar y gestionar los productos.
    public DbSet<Producto> Productos => Set<Producto>();
    /// <summary>
    /// Representa los impuestos configurados por empresa.
    /// </summary>
    public DbSet<Impuesto> Impuestos => Set<Impuesto>();
    /// <summary>
    /// <summary>
    /// Representa las cotizaciones registradas por empresa.
    /// </summary>
    public DbSet<Cotizacion> Cotizaciones => Set<Cotizacion>();

    /// <summary>
    /// Representa los detalles de las cotizaciones.
    /// </summary>
    public DbSet<CotizacionDetalle> CotizacionDetalles => Set<CotizacionDetalle>();
    /// Configura las relaciones y restricciones
    /// de las entidades mediante Entity Framework Core.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ======================================================
        // CONFIGURACIÓN DE ENTIDADES PRINCIPALES
        // ======================================================

        modelBuilder.ApplyConfiguration(new EmpresaConfiguration());

        modelBuilder.ApplyConfiguration(new ConfiguracionRegionalConfiguration());

        modelBuilder.ApplyConfiguration(new UsuarioConfiguration());
        modelBuilder.ApplyConfiguration(new ClienteConfiguration());

        // ======================================================
        // CONFIGURACIÓN DE ROLES Y PERMISOS
        // ======================================================

        modelBuilder.ApplyConfiguration(new RolConfiguration());

        modelBuilder.ApplyConfiguration(new PermisoConfiguration());

        modelBuilder.ApplyConfiguration(new UsuarioRolConfiguration());

        modelBuilder.ApplyConfiguration(new RolPermisoConfiguration());

        // Registra la configuración de las categorías de productos.
        modelBuilder.ApplyConfiguration(new CategoriaProductoConfiguration());

        // Registra la configuración de los productos.
        modelBuilder.ApplyConfiguration(new ProductoConfiguration());
        // Registra la configuración de los impuestos.
        modelBuilder.ApplyConfiguration(new ImpuestoConfiguration());
        modelBuilder.ApplyConfiguration(new CotizacionConfiguration());
        modelBuilder.ApplyConfiguration(new CotizacionDetalleConfiguration());
    }
}
