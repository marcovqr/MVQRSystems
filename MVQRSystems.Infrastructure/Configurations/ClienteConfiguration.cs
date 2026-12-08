
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Define la configuración de persistencia de la entidad Cliente.
/// Establece nombres, longitudes, obligatoriedad, índices y relaciones
/// que Entity Framework Core utilizará al generar la tabla.
/// </summary>
public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    /// <summary>
    /// Configura las propiedades y relaciones de la entidad Cliente.
    /// </summary>
    /// <param name="builder">
    /// Constructor utilizado para definir el mapeo de la entidad.
    /// </param>
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        // Nombre de la tabla en SQL Server.
        builder.ToTable("Clientes");

        // Clave primaria.
        builder.HasKey(c => c.Id);

        // Identificador generado por la base de datos.
        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        // Empresa propietaria: obligatoria.
        builder.Property(c => c.EmpresaId)
            .IsRequired();

        // Tipo de cliente.
        builder.Property(c => c.TipoCliente)
            .HasMaxLength(20)
            .IsRequired();

        // Tipo de identificación.
        builder.Property(c => c.TipoIdentificacion)
            .HasMaxLength(20)
            .IsRequired();

        // Número de identificación.
        builder.Property(c => c.Identificacion)
            .HasMaxLength(30)
            .IsRequired();

        // Índice único por empresa e identificación.
        // Permite que diferentes empresas registren el mismo número.
        builder.HasIndex(c => new { c.EmpresaId, c.Identificacion })
            .IsUnique()
            .HasDatabaseName("IX_Clientes_EmpresaId_Identificacion");

        // Datos de persona natural.
        builder.Property(c => c.Nombres)
            .HasMaxLength(150);

        builder.Property(c => c.Apellidos)
            .HasMaxLength(150);

        // Datos de persona jurídica.
        builder.Property(c => c.RazonSocial)
            .HasMaxLength(200);

        builder.Property(c => c.NombreComercial)
            .HasMaxLength(150);

        // Datos de contacto.
        builder.Property(c => c.Email)
            .HasMaxLength(254);

        builder.Property(c => c.Telefono)
            .HasMaxLength(30);

        builder.Property(c => c.Celular)
            .HasMaxLength(30);

        // Dirección del cliente.
        builder.Property(c => c.Direccion)
            .HasMaxLength(300);

        // Observaciones adicionales.
        builder.Property(c => c.Notas)
            .HasMaxLength(1000);

        // Estado del cliente.
        builder.Property(c => c.Estado)
            .IsRequired();

        // Fechas de control.
        builder.Property(c => c.FechaCreacion)
            .IsRequired();

        builder.Property(c => c.FechaActualizacion)
            .IsRequired(false);

        // Relación muchos a uno con Empresa.
        builder.HasOne(c => c.Empresa)
         .WithMany(e => e.Clientes)
         .HasForeignKey(c => c.EmpresaId)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
