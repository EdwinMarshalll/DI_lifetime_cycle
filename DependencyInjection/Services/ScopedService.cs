namespace DependencyInjection.Services;

public class ScopedService : IScopedService
{
    private readonly Guid _id;

    public ScopedService()
    {
        _id = Guid.NewGuid();
    }

    public Guid GetGuid()
    {
        return _id;
    }
}