
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Define la configuración de persistencia de ConfiguracionRegional.
/// Establece nombres, tipos, longitudes, obligatoriedad y relaciones
/// que Entity Framework Core utilizará al generar la tabla.
/// </summary>
public class ConfiguracionRegionalConfiguration
    : IEntityTypeConfiguration<ConfiguracionRegional>
{
    /// <summary>
    /// Configura las propiedades y restricciones de la entidad.
    /// </summary>
    /// <param name="builder">
    /// Constructor utilizado para definir el mapeo de la entidad.
    /// </param>
    public void Configure(EntityTypeBuilder<ConfiguracionRegional> builder)
    {
        // Nombre de la tabla en SQL Server.
        builder.ToTable("ConfiguracionesRegionales");

        // Clave primaria.
        builder.HasKey(c => c.Id);

        // Identificador generado por la base de datos.
        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        // Empresa relacionada: obligatoria.
        builder.Property(c => c.EmpresaId)
            .IsRequired();

        // País.
        builder.Property(c => c.Pais)
            .HasMaxLength(100)
            .IsRequired();

        // Código ISO del país.
        builder.Property(c => c.CodigoPais)
            .HasMaxLength(2)
            .IsRequired();

        // Moneda.
        builder.Property(c => c.Moneda)
            .HasMaxLength(50)
            .IsRequired();

        // Código ISO 4217 de la moneda.
        builder.Property(c => c.CodigoMoneda)
            .HasMaxLength(3)
            .IsRequired();

        // Símbolo monetario.
        builder.Property(c => c.SimboloMoneda)
            .HasMaxLength(10)
            .IsRequired();

        // Idioma.
        builder.Property(c => c.Idioma)
            .HasMaxLength(10)
            .IsRequired();

        // Formato de fecha.
        builder.Property(c => c.FormatoFecha)
            .HasMaxLength(30)
            .IsRequired();

        // Zona horaria.
        builder.Property(c => c.ZonaHoraria)
            .HasMaxLength(100)
            .IsRequired();

        // Código telefónico internacional.
        builder.Property(c => c.CodigoTelefonico)
            .HasMaxLength(10)
            .IsRequired();

        // Observaciones adicionales.
        builder.Property(c => c.Notas)
            .HasMaxLength(1000)
            .IsRequired(false);

        // Índice único: una configuración regional por empresa.
        builder.HasIndex(c => c.EmpresaId)
            .IsUnique();
    }
}
