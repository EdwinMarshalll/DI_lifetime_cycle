namespace DependencyInjection.Services;

public class SingletonService : ISingletonService
{
    private readonly Guid _id;

    public SingletonService()
    {
        _id = Guid.NewGuid();
    }

    public Guid GetGuid()
    {
        return _id;
    }
}