
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Configuración de la relación entre roles y permisos.
/// </summary>
public class RolPermisoConfiguration : IEntityTypeConfiguration<RolPermiso>
{
    public void Configure(EntityTypeBuilder<RolPermiso> builder)
    {
        // Nombre de la tabla intermedia.
        builder.ToTable("RolPermisos");

        // Clave primaria compuesta.
        builder.HasKey(rp => new { rp.RolId, rp.PermisoId });

        // Relación: un rol puede tener varios permisos.
        builder.HasOne(rp => rp.Rol)
            .WithMany(r => r.RolesPermisos)
            .HasForeignKey(rp => rp.RolId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación: un permiso puede pertenecer a varios roles.
        builder.HasOne(rp => rp.Permiso)
            .WithMany(p => p.RolesPermisos)
            .HasForeignKey(rp => rp.PermisoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Fecha de asignación obligatoria.
        builder.Property(rp => rp.FechaAsignacion)
            .IsRequired();

        // Notas opcionales.
        builder.Property(rp => rp.Notas)
            .HasMaxLength(1000)
            .IsRequired(false);

        // Índice para facilitar búsquedas por permiso.
        builder.HasIndex(rp => rp.PermisoId)
            .HasDatabaseName("IX_RolPermisos_PermisoId");
    }
}
