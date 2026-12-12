using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfusionesLitoral.DAL.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("Roles");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.SueldoBase)
            .HasPrecision(18, 2);

        builder.Property(r => r.Activo)
            .HasDefaultValue(true);

        // Permite "Operario" o "Supervisora" en distintas áreas, pero sin repetir dentro de la misma área
        builder.HasIndex(r => new { r.AreaId, r.Nombre })
            .IsUnique();

        // Clave alternativa (Id, AreaId) para que Empleados referencie ambos juntos
        builder.HasAlternateKey(r => new { r.Id, r.AreaId });

        builder.HasOne(r => r.Area)
            .WithMany(a => a.Roles)
            .HasForeignKey(r => r.AreaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}