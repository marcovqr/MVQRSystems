
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Define la configuración de persistencia de la entidad Cotizacion.
/// </summary>
public class CotizacionConfiguration : IEntityTypeConfiguration<Cotizacion>
{
    #region Configuración de la tabla

    /// <summary>
    /// Configura las propiedades, restricciones, índices y relaciones
    /// de la entidad Cotizacion.
    /// </summary>
    /// <param name="builder">Constructor de configuración de la entidad.</param>
    public void Configure(EntityTypeBuilder<Cotizacion> builder)
    {
        builder.ToTable("Cotizaciones");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Numero)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(c => c.Estado)
            .IsRequired()
            .HasMaxLength(30)
            .HasDefaultValue("Borrador");

        #region Datos históricos de la empresa

        builder.Property(c => c.EmpresaNombre)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.EmpresaRuc)
            .HasMaxLength(20);

        builder.Property(c => c.EmpresaDireccion)
            .HasMaxLength(300);

        builder.Property(c => c.EmpresaTelefono)
            .HasMaxLength(30);

        builder.Property(c => c.EmpresaCorreo)
            .HasMaxLength(150);

        builder.Property(c => c.EmpresaLogotipoUrl)
            .HasMaxLength(500);

        #endregion

        #region Datos históricos del cliente

        builder.Property(c => c.ClienteNombre)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.ClienteIdentificacion)
            .HasMaxLength(20);

        builder.Property(c => c.ClienteDireccion)
            .HasMaxLength(300);

        builder.Property(c => c.ClienteTelefono)
            .HasMaxLength(30);

        builder.Property(c => c.ClienteCorreo)
            .HasMaxLength(150);

        #endregion

        #region Fechas y moneda

        builder.Property(c => c.FechaEmision)
            .IsRequired();

        builder.Property(c => c.CodigoMoneda)
            .IsRequired()
            .HasMaxLength(3)
            .HasDefaultValue("USD");

        #endregion

        #region Valores económicos

        builder.Property(c => c.Subtotal)
            .HasPrecision(18, 2);

        builder.Property(c => c.Descuento)
            .HasPrecision(18, 2);

        builder.Property(c => c.Impuesto)
            .HasPrecision(18, 2);

        builder.Property(c => c.Total)
            .HasPrecision(18, 2);

        #endregion

        #region Información comercial

        builder.Property(c => c.Observaciones)
            .HasMaxLength(1000);

        builder.Property(c => c.Condiciones)
            .HasMaxLength(2000);

        builder.Property(c => c.MotivoAnulacion)
            .HasMaxLength(500);

        // Configuración del título y duración estimada del trabajo.
        builder.Property(c => c.TituloTrabajo)
            .HasMaxLength(200);

        builder.Property(c => c.DuracionEstimada)
            .HasMaxLength(100);


        #endregion

        #region Control y fechas

        builder.Property(c => c.FechaCreacion)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(c => c.Notas)
            .HasMaxLength(1000);

        #endregion

        #region Índices

        builder.HasIndex(c => new { c.EmpresaId, c.Numero })
            .IsUnique();

        builder.HasIndex(c => new { c.EmpresaId, c.Estado });

        builder.HasIndex(c => c.ClienteId);

        #endregion

        #region Relaciones

        builder.HasOne(c => c.Empresa)
            .WithMany()
            .HasForeignKey(c => c.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Cliente)
            .WithMany()
            .HasForeignKey(c => c.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Detalles)
            .WithOne(d => d.Cotizacion)
            .HasForeignKey(d => d.CotizacionId)
            .OnDelete(DeleteBehavior.Restrict);

        #endregion
    }

    #endregion
}

