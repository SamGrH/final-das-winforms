using InfusionesLitoral.DAL.Context;

namespace InfusionesLitoral.BLL.Services;

public class DatabaseService
{
    private readonly DatabaseInitializer _initializer;

    public DatabaseService()
        : this(new DatabaseInitializer(new DbContextFactory()))
    {
    }

    public DatabaseService(DatabaseInitializer initializer)
    {
        _initializer = initializer;
    }

    public void Inicializar()
    {
        _initializer.Initialize();
    }
}
