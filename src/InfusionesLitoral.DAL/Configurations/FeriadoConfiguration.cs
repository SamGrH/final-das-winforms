using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfusionesLitoral.DAL.Configurations;

public class FeriadoConfiguration : IEntityTypeConfiguration<Feriado>
{
    public void Configure(EntityTypeBuilder<Feriado> builder)
    {
        builder.ToTable("Feriados");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Fecha)
            .HasColumnType("date");

        builder.Property(f => f.Descripcion)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(f => f.Fecha)
            .IsUnique();
    }
}