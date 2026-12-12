using InfusionesLitoral.Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InfusionesLitoral.DAL.Configurations;

public class EmpleadoConfiguration : IEntityTypeConfiguration<Empleado>
{
    public void Configure(EntityTypeBuilder<Empleado> builder)
    {
        builder.ToTable("Empleados");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Legajo)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.Dni)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Apellido)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.FechaIngreso)
            .HasColumnType("date");

        builder.Property(e => e.Activo)
            .HasDefaultValue(true);

        builder.HasIndex(e => e.Legajo)
            .IsUnique();

        builder.HasIndex(e => e.Dni)
            .IsUnique();

        // Propiedades calculadas: explícitamente ignoradas para que no creen columnas
        builder.Ignore(e => e.NombreCompleto);
        builder.Ignore(e => e.SueldoBase);

        builder.HasOne(e => e.Area)
            .WithMany(a => a.Empleados)
            .HasForeignKey(e => e.AreaId)
            .OnDelete(DeleteBehavior.Restrict);

        // FK compuesta (RolId, AreaId) -> Roles(Id, AreaId): garantiza a nivel SQL que el rol pertenezca al área
        builder.HasOne(e => e.Rol)
            .WithMany(r => r.Empleados)
            .HasForeignKey(e => new { e.RolId, e.AreaId })
            .HasPrincipalKey(r => new { r.Id, r.AreaId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}