namespace AdminCli.Cli;

/// <summary>
/// Minimal explicit service provider assigned to <c>ConsoleApp.ServiceProvider</c>; ConsoleAppFramework resolves command
/// class constructor parameters through it. Lazy singletons only — no reflection, no assembly scanning (AOT-safe).
/// </summary>
internal sealed class CliServiceProvider : IServiceProvider, IDisposable
{
    private readonly Dictionary<Type, Lazy<object>> _services = [];

    public CliServiceProvider AddSingleton<T>(Func<T> factory) where T : class
    {
        _services[typeof(T)] = new Lazy<object>(() => factory());
        return this;
    }

    public object? GetService(Type serviceType) =>
        _services.TryGetValue(serviceType, out var service) ? service.Value : null;

    public void Dispose()
    {
        foreach (var service in _services.Values)
        {
            if (service.IsValueCreated && service.Value is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}
