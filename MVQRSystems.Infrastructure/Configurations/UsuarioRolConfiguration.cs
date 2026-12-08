using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRol>
{
    public void Configure(EntityTypeBuilder<UsuarioRol> builder)
    {
        // Tabla intermedia entre usuarios y roles.
        builder.ToTable("UsuarioRoles");

        // Clave primaria compuesta.
        builder.HasKey(ur => new { ur.UsuarioId, ur.RolId });

        // Empresa a la que pertenece la asignación.
        builder.Property(ur => ur.EmpresaId)
            .IsRequired();

        // Fecha de asignación obligatoria.
        builder.Property(ur => ur.FechaAsignacion)
            .IsRequired();

        // Observaciones opcionales.
        builder.Property(ur => ur.Notas)
            .HasMaxLength(1000);

        // El usuario debe pertenecer a la misma empresa
        // indicada en la asignación.
        builder.HasOne(ur => ur.Usuario)
            .WithMany(u => u.UsuariosRoles)
            .HasForeignKey(ur => new { ur.EmpresaId, ur.UsuarioId })
            .HasPrincipalKey(u => new { u.EmpresaId, u.Id })
            .OnDelete(DeleteBehavior.Restrict);

        // El rol también debe pertenecer a esa misma empresa.
        builder.HasOne(ur => ur.Rol)
            .WithMany(r => r.UsuariosRoles)
            .HasForeignKey(ur => new { ur.EmpresaId, ur.RolId })
            .HasPrincipalKey(r => new { r.EmpresaId, r.Id })
            .OnDelete(DeleteBehavior.Restrict);

        // Índice para consultar las asignaciones por rol.
        builder.HasIndex(ur => ur.RolId)
            .HasDatabaseName("IX_UsuarioRoles_RolId");
    }
}