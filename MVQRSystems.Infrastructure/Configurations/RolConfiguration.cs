using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        // Tabla principal.
        builder.ToTable("Roles");

        // Clave primaria.
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        // Empresa propietaria del rol.
        builder.Property(r => r.EmpresaId)
            .IsRequired();

        // Nombre obligatorio.
        builder.Property(r => r.Nombre)
            .HasMaxLength(100)
            .IsRequired();

        // Descripción opcional.
        builder.Property(r => r.Descripcion)
            .HasMaxLength(500);

        builder.Property(r => r.Estado)
            .IsRequired();

        builder.Property(r => r.FechaCreacion)
            .IsRequired();

        builder.Property(r => r.FechaActualizacion);

        // Observaciones opcionales.
        builder.Property(r => r.Notas)
            .HasMaxLength(1000);

        // Un nombre de rol no se puede repetir dentro de la misma empresa.
        builder.HasIndex(r => new { r.EmpresaId, r.Nombre })
            .IsUnique()
            .HasDatabaseName("UX_Roles_EmpresaId_Nombre");

        // Relación: una empresa puede tener muchos roles.
        builder.HasOne(r => r.Empresa)
            .WithMany(e => e.Roles)
            .HasForeignKey(r => r.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}