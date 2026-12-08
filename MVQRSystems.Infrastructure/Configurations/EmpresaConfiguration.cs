
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Define la configuración de persistencia de la entidad Empresa.
/// Establece nombres, longitudes, obligatoriedad y relaciones
/// que Entity Framework Core utilizará al generar la tabla.
/// </summary>
public class EmpresaConfiguration : IEntityTypeConfiguration<Empresa>
{
    /// <summary>
    /// Configura las propiedades y relaciones de la entidad Empresa.
    /// </summary>
    /// <param name="builder">
    /// Constructor utilizado para definir el mapeo de la entidad.
    /// </param>
    public void Configure(EntityTypeBuilder<Empresa> builder)
    {
        // Nombre de la tabla en SQL Server.
        builder.ToTable("Empresas");

        // Clave primaria.
        builder.HasKey(e => e.Id);

        // Identificador generado por la base de datos.
        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        // Nombre comercial: obligatorio.
        builder.Property(e => e.NombreComercial)
            .HasMaxLength(150)
            .IsRequired();

        // Razón social: opcional.
        builder.Property(e => e.RazonSocial)
            .HasMaxLength(200);

        // Identificación tributaria: opcional.
        builder.Property(e => e.Ruc)
            .HasMaxLength(30);

        // Logotipo: referencia al archivo almacenado.
        builder.Property(e => e.Logo)
            .HasMaxLength(500);

        // Colores corporativos.
        builder.Property(e => e.ColorPrimario)
            .HasMaxLength(7);

        builder.Property(e => e.ColorSecundario)
            .HasMaxLength(7);

        // Dirección empresarial.
        builder.Property(e => e.Direccion)
            .HasMaxLength(300);

        // Datos de contacto.
        builder.Property(e => e.Telefono)
            .HasMaxLength(30);

        builder.Property(e => e.WhatsApp)
            .HasMaxLength(30);

        builder.Property(e => e.Correo)
            .HasMaxLength(254);

        builder.Property(e => e.SitioWeb)
            .HasMaxLength(255);

        // Observaciones adicionales.
        builder.Property(e => e.Notas)
            .HasMaxLength(1000);

        // Estado de la empresa: obligatorio.
        builder.Property(e => e.Estado)
            .IsRequired();

        // Fechas de control.
        builder.Property(e => e.FechaCreacion)
            .IsRequired();

        builder.Property(e => e.FechaActualizacion)
            .IsRequired(false);

        // Relación uno a uno con ConfiguracionRegional.
        // La configuración regional utiliza EmpresaId como clave foránea.
        builder.HasOne(e => e.ConfiguracionRegional)
            .WithOne(c => c.Empresa)
            .HasForeignKey<ConfiguracionRegional>(c => c.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
