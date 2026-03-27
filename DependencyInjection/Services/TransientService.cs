namespace DependencyInjection.Services;

public class TransientService : ITransientService
{
    private readonly Guid _id;

    public TransientService()
    {
        _id = Guid.NewGuid();
    }

    public Guid GetGuid()
    {
        return _id;
    }
}