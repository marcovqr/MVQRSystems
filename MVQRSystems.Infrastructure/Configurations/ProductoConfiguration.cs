
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Configura las propiedades, restricciones e índices
/// de la entidad Producto en SQL Server.
/// </summary>
public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    #region Configuración de la tabla

    /// <summary>
    /// Define la estructura de la tabla Productos
    /// y las relaciones de la entidad.
    /// </summary>
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        // Define el nombre de la tabla.
        builder.ToTable("Productos");

        // Define la clave primaria autoincremental.
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        // Configura el código interno del producto.
        builder.Property(p => p.Codigo)
            .HasMaxLength(50)
            .IsRequired();

        // Configura el nombre comercial.
        builder.Property(p => p.Nombre)
            .HasMaxLength(200)
            .IsRequired();

        // Configura la descripción opcional.
        builder.Property(p => p.Descripcion)
            .HasMaxLength(1000);

        // Configura la unidad de medida.
        builder.Property(p => p.UnidadMedida)
            .HasMaxLength(30)
            .IsRequired();

        // Configura el precio de venta con dos decimales.
        builder.Property(p => p.PrecioVenta)
            .HasPrecision(18, 2)
            .IsRequired();

        // Configura el costo referencial opcional.
        builder.Property(p => p.CostoReferencial)
            .HasPrecision(18, 2);

        // Configura la dirección de la imagen.
        builder.Property(p => p.ImagenUrl)
            .HasMaxLength(500);

        // Configura las observaciones.
        builder.Property(p => p.Notas)
            .HasMaxLength(1000);

        // Define el estado activo por defecto.
        builder.Property(p => p.Estado)
            .HasDefaultValue(true);

        // Configura la fecha de creación.
        builder.Property(p => p.FechaCreacion)
            .HasDefaultValueSql("GETUTCDATE()");

        // Evita códigos de producto duplicados
        // dentro de una misma empresa.
        builder.HasIndex(p => new { p.EmpresaId, p.Codigo })
            .IsUnique();

        // Configura la relación con Empresa.
        builder.HasOne(p => p.Empresa)
            .WithMany()
            .HasForeignKey(p => p.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configura la relación con la categoría.
        // Garantiza que el producto y la categoría pertenezcan
        // a la misma empresa.
        builder.HasOne(p => p.CategoriaProducto)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => new { p.EmpresaId, p.CategoriaProductoId })
            .HasPrincipalKey(c => new { c.EmpresaId, c.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }

    #endregion // Fin de la configuración de la tabla.
}
