using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfusionesLitoral.DAL.Configurations;

public class LiquidacionDetalleConfiguration : IEntityTypeConfiguration<LiquidacionDetalle>
{
    public void Configure(EntityTypeBuilder<LiquidacionDetalle> builder)
    {
        builder.ToTable("LiquidacionDetalles");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Tipo)
            .HasConversion<int>();

        builder.Property(d => d.Descripcion)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(d => d.Cantidad)
            .HasPrecision(10, 2);

        builder.Property(d => d.Monto)
            .HasPrecision(18, 2);

        // Composición: si se elimina una liquidación, sus renglones de detalle no tienen sentido sin ella
        builder.HasOne(d => d.Liquidacion)
            .WithMany(l => l.Detalles)
            .HasForeignKey(d => d.LiquidacionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}