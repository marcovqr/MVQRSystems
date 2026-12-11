
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVQRSystems.Domain.Entities;

namespace MVQRSystems.Infrastructure.Configurations;

/// <summary>
/// Define la configuración de persistencia de la entidad CotizacionDetalle.
/// </summary>
public class CotizacionDetalleConfiguration : IEntityTypeConfiguration<CotizacionDetalle>
{
    #region Configuración de la tabla

    /// <summary>
    /// Configura las propiedades, restricciones, índices y relaciones
    /// de los detalles de cotización.
    /// </summary>
    /// <param name="builder">Constructor de configuración de la entidad.</param>
    public void Configure(EntityTypeBuilder<CotizacionDetalle> builder)
    {
        builder.ToTable("CotizacionDetalles");

        builder.HasKey(d => d.Id);

        // Configuración del tipo de detalle de la cotización.
        builder.Property(d => d.TipoDetalle)
            .IsRequired()
            .HasMaxLength(20);

        #region Datos históricos del producto o servicio

        builder.Property(d => d.Codigo)
            .HasMaxLength(50);

        builder.Property(d => d.Descripcion)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(d => d.UnidadMedida)
            .IsRequired()
            .HasMaxLength(30);

        #endregion

        #region Cantidades y valores comerciales

        builder.Property(d => d.Cantidad)
            .HasPrecision(18, 4);

        builder.Property(d => d.PrecioUnitario)
            .HasPrecision(18, 2);

        builder.Property(d => d.DescuentoPorcentaje)
            .HasPrecision(5, 2);

        builder.Property(d => d.DescuentoValor)
            .HasPrecision(18, 2);

        #endregion

        #region Impuestos

        builder.Property(d => d.PorcentajeImpuesto)
            .HasPrecision(5, 2);

        builder.Property(d => d.ValorImpuesto)
            .HasPrecision(18, 2);

        #endregion

        #region Totales

        builder.Property(d => d.Subtotal)
            .HasPrecision(18, 2);

        builder.Property(d => d.Total)
            .HasPrecision(18, 2);

        #endregion

        #region Información adicional

        builder.Property(d => d.Notas)
            .HasMaxLength(1000);

        #endregion

        #region Índices

        builder.HasIndex(d => d.CotizacionId);

        builder.HasIndex(d => d.ProductoId);

        builder.HasIndex(d => d.ImpuestoId);

        #endregion

        #region Relaciones

        builder.HasOne(d => d.Cotizacion)
            .WithMany(c => c.Detalles)
            .HasForeignKey(d => d.CotizacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Producto)
            .WithMany()
            .HasForeignKey(d => d.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.Impuesto)
            .WithMany()
            .HasForeignKey(d => d.ImpuestoId)
            .OnDelete(DeleteBehavior.Restrict);
        // Configuración del estado del detalle.
        builder.Property(d => d.Estado)
            .IsRequired()
            .HasDefaultValue(true);

        #endregion
    }

    #endregion
}
