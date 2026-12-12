using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfusionesLitoral.DAL.Configurations;

public class ConceptoSalarialConfiguration : IEntityTypeConfiguration<ConceptoSalarial>
{
    public void Configure(EntityTypeBuilder<ConceptoSalarial> builder)
    {
        builder.ToTable("ConceptosSalariales");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Tipo)
            .HasConversion<int>();

        builder.Property(c => c.TipoCalculo)
            .HasConversion<int>();

        builder.Property(c => c.Valor)
            .HasPrecision(18, 2);

        builder.Property(c => c.Activo)
            .HasDefaultValue(true);

        builder.HasIndex(c => c.Nombre)
            .IsUnique();
    }
}