
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Define la configuración de persistencia de la entidad Impuesto.
/// </summary>
public class ImpuestoConfiguration : IEntityTypeConfiguration<Impuesto>
{
    #region Configuración de la tabla

    /// <summary>
    /// Configura las propiedades, restricciones e índices de Impuesto.
    /// </summary>
    /// <param name="builder">Constructor de configuración de la entidad.</param>
    public void Configure(EntityTypeBuilder<Impuesto> builder)
    {
        builder.ToTable("Impuestos");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Codigo)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(i => i.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.Porcentaje)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(i => i.Descripcion)
            .HasMaxLength(250);

        builder.Property(i => i.Estado)
            .HasDefaultValue(true);

        builder.Property(i => i.FechaCreacion)
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(i => i.Notas)
            .HasMaxLength(1000);

        builder.HasIndex(i => new { i.EmpresaId, i.Codigo })
            .IsUnique();

        builder.HasOne(i => i.Empresa)
            .WithMany()
            .HasForeignKey(i => i.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

    }

    #endregion
}
