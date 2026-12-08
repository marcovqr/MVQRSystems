
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Configuración de la entidad Permiso para Entity Framework Core.
/// Define restricciones, longitudes e índices.
/// </summary>
public class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
{
    public void Configure(EntityTypeBuilder<Permiso> builder)
    {
        // Nombre de la tabla.
        builder.ToTable("Permisos");

        // Clave primaria.
        builder.HasKey(p => p.Id);

        // Identificador autogenerado.
        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        // Nombre obligatorio.
        builder.Property(p => p.Nombre)
            .HasMaxLength(150)
            .IsRequired();

        // Código único del permiso.
        builder.Property(p => p.Codigo)
            .HasMaxLength(100)
            .IsRequired();

        // Módulo al que pertenece el permiso.
        builder.Property(p => p.Modulo)
            .HasMaxLength(100)
            .IsRequired();

        // Descripción opcional.
        builder.Property(p => p.Descripcion)
            .HasMaxLength(500)
            .IsRequired(false);

        // Estado obligatorio.
        builder.Property(p => p.Estado)
            .IsRequired();

        // Fecha de creación obligatoria.
        builder.Property(p => p.FechaCreacion)
            .IsRequired();

        // Fecha de actualización opcional.
        builder.Property(p => p.FechaActualizacion)
            .IsRequired(false);

        // Notas opcionales.
        builder.Property(p => p.Notas)
            .HasMaxLength(1000)
            .IsRequired(false);

        // Evita registrar dos permisos con el mismo código.
        builder.HasIndex(p => p.Codigo)
            .IsUnique()
            .HasDatabaseName("UX_Permisos_Codigo");
    }
}
