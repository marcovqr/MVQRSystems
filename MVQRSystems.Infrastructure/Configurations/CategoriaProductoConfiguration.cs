
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Configura las propiedades, restricciones e índices
/// de la entidad CategoriaProducto en SQL Server.
/// </summary>
public class CategoriaProductoConfiguration
    : IEntityTypeConfiguration<CategoriaProducto>
{
    #region Configuración de la tabla

    /// <summary>
    /// Define la estructura de la tabla CategoriaProductos
    /// y las relaciones de la entidad.
    /// </summary>
    public void Configure(EntityTypeBuilder<CategoriaProducto> builder)
    {
        // Define el nombre de la tabla en la base de datos.
        builder.ToTable("CategoriasProductos");

        // Define la clave primaria autoincremental.
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        // Configura el código de la categoría.
        builder.Property(c => c.Codigo)
            .HasMaxLength(30)
            .IsRequired();

        // Configura el nombre de la categoría.
        builder.Property(c => c.Nombre)
            .HasMaxLength(150)
            .IsRequired();

        // Configura la descripción opcional.
        builder.Property(c => c.Descripcion)
            .HasMaxLength(500);

        // Configura las observaciones opcionales.
        builder.Property(c => c.Notas)
            .HasMaxLength(1000);

        // Define el estado activo por defecto.
        builder.Property(c => c.Estado)
            .HasDefaultValue(true);

        // Configura la fecha de creación.
        builder.Property(c => c.FechaCreacion)
            .HasDefaultValueSql("GETUTCDATE()");

        // Configura el índice único para evitar códigos
        // repetidos dentro de una misma empresa.
        builder.HasIndex(c => new { c.EmpresaId, c.Codigo })
            .IsUnique();

        // Configura la relación con Empresa.
        builder.HasOne(c => c.Empresa)
            .WithMany()
            .HasForeignKey(c => c.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configura la relación con los productos.
        builder.HasMany(c => c.Productos)
            .WithOne(p => p.CategoriaProducto)
            .HasForeignKey(p => p.CategoriaProductoId)
            .OnDelete(DeleteBehavior.Restrict);
        // Define una clave alternativa para garantizar
        // la combinación única de empresa e identificador.
        builder.HasAlternateKey(c => new { c.EmpresaId, c.Id });
    }

    #endregion // Fin de la configuración de la tabla.
}
