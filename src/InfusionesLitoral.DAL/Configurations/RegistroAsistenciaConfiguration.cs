using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfusionesLitoral.DAL.Configurations;

public class RegistroAsistenciaConfiguration : IEntityTypeConfiguration<RegistroAsistencia>
{
    public void Configure(EntityTypeBuilder<RegistroAsistencia> builder)
    {
        builder.ToTable("RegistrosAsistencia");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Fecha)
            .HasColumnType("date");

        builder.Property(r => r.HoraEntrada)
            .HasColumnType("time");

        builder.Property(r => r.HoraSalida)
            .HasColumnType("time");

        builder.Property(r => r.HorasExtras)
            .HasPrecision(5, 2);

        // Un empleado no puede tener dos fichadas duplicadas para el mismo día
        builder.HasIndex(r => new { r.EmpleadoId, r.Fecha })
            .IsUnique();

        builder.HasOne(r => r.Empleado)
            .WithMany(e => e.RegistrosAsistencia)
            .HasForeignKey(r => r.EmpleadoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}