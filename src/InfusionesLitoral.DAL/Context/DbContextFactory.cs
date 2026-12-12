using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InfusionesLitoral.DAL.Context;

public class DbContextFactory : IDesignTimeDbContextFactory<InfusionesLitoralDbContext>
{
    public const string DefaultConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=InfusionesLitoralDB;Trusted_Connection=True;TrustServerCertificate=True;";

    private readonly string _connectionString;

    public DbContextFactory()
        : this(Environment.GetEnvironmentVariable("INFUSIONES_LITORAL_CS") ?? DefaultConnectionString)
    {
    }

    public DbContextFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public InfusionesLitoralDbContext CreateDbContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<InfusionesLitoralDbContext>();
        optionsBuilder.UseSqlServer(_connectionString);
        return new InfusionesLitoralDbContext(optionsBuilder.Options);
    }

    public InfusionesLitoralDbContext CreateDbContext(string[] args)
    {
        return CreateDbContext();
    }
}
