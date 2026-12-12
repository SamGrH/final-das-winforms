using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfusionesLitoral.DAL.Configurations;

public class LiquidacionConfiguration : IEntityTypeConfiguration<Liquidacion>
{
    public void Configure(EntityTypeBuilder<Liquidacion> builder)
    {
        builder.ToTable("Liquidaciones");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.FechaLiquidacion)
            .HasColumnType("datetime2");

        builder.Property(l => l.SueldoBase).HasPrecision(18, 2);
        builder.Property(l => l.TotalAdicionales).HasPrecision(18, 2);
        builder.Property(l => l.TotalHorasExtras).HasPrecision(18, 2);
        builder.Property(l => l.TotalDeducciones).HasPrecision(18, 2);
        builder.Property(l => l.TotalDescuentosDemora).HasPrecision(18, 2);
        builder.Property(l => l.SueldoNeto).HasPrecision(18, 2);

        // ADR-03: impide liquidar dos veces el mismo período para el mismo empleado
        builder.HasIndex(l => new { l.EmpleadoId, l.Anio, l.Mes })
            .IsUnique();

        builder.HasOne(l => l.Empleado)
            .WithMany(e => e.Liquidaciones)
            .HasForeignKey(l => l.EmpleadoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}