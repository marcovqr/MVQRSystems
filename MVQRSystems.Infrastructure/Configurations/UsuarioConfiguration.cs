
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Define la configuración de persistencia de la entidad Usuario.
/// Establece propiedades, restricciones, índices y relaciones.
/// </summary>
public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        // Nombre de la tabla.
        builder.ToTable("Usuarios");

        // Clave primaria.
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .ValueGeneratedOnAdd();

        // Clave alternativa para garantizar la relación
        // del usuario dentro de su empresa.
        builder.HasAlternateKey(u => new { u.EmpresaId, u.Id })
            .HasName("AK_Usuarios_EmpresaId_Id");

        // Relación con Empresa.
        builder.Property(u => u.EmpresaId)
            .IsRequired();

        // Nombre completo.
        builder.Property(u => u.Nombre)
            .HasMaxLength(150)
            .IsRequired();

        // Nombre de usuario.
        builder.Property(u => u.NombreUsuario)
            .HasMaxLength(50)
            .IsRequired();

        // Correo electrónico.
        builder.Property(u => u.Email)
            .HasMaxLength(254)
            .IsRequired();

        // Hash de contraseña.
        builder.Property(u => u.PasswordHash)
            .HasMaxLength(500)
            .IsRequired();

        // Estado.
        builder.Property(u => u.Estado)
            .IsRequired();

        // Fechas.
        builder.Property(u => u.FechaCreacion)
            .IsRequired();

        builder.Property(u => u.FechaActualizacion)
            .IsRequired(false);

        // Nombre de usuario único por empresa.
        builder.HasIndex(u => new
        {
            u.EmpresaId,
            u.NombreUsuario
        })
        .IsUnique()
        .HasDatabaseName("UX_Usuarios_Empresa_NombreUsuario");

        // Correo único por empresa.
        builder.HasIndex(u => new
        {
            u.EmpresaId,
            u.Email
        })
        .IsUnique()
        .HasDatabaseName("UX_Usuarios_Empresa_Email");

        // Relación: muchos usuarios pertenecen a una empresa.
        builder.HasOne(u => u.Empresa)
            .WithMany()
            .HasForeignKey(u => u.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
