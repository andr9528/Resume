using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Resume.Abstraction.Interfaces.Startup;

namespace Resume.Startup;

public abstract class ModularStartup<TApplicationBuilder>
{
    private readonly ICollection<IServiceStartupModule> serviceModules;
    private readonly ICollection<IApplicationStartupModule<TApplicationBuilder>> applicationModules;
    private readonly Queue<Action<ILogger>> delayedLogActions = new();
    private readonly Stopwatch startupStopwatch = Stopwatch.StartNew();

    protected ModularStartup()
    {
        serviceModules = new List<IServiceStartupModule>();
        applicationModules = new List<IApplicationStartupModule<TApplicationBuilder>>();
        QueueStartupLog("Modular startup constructed.");
    }

    public IServiceCollection Services { get; protected set; } = null!;
    public IServiceProvider ServiceProvider { get; protected set; } = null!;

    protected void QueueStartupLog(string message)
    {
        QueueStartupLog(logger => logger.LogDebug("{Message}", message));
    }

    protected void QueueStartupLog(Action<ILogger> logAction)
    {
        ArgumentNullException.ThrowIfNull(logAction);

        DateTimeOffset queuedAt = DateTimeOffset.Now;
        long elapsed = startupStopwatch.ElapsedMilliseconds;

        delayedLogActions.Enqueue(logger =>
        {
            using IDisposable? scope = logger.BeginScope("Queued {QueuedAt:HH:mm:ss.fff} | Startup +{Elapsed} ms",
                queuedAt, elapsed);

            logAction(logger);
        });
    }

    public void FlushStartupLogs()
    {
        ArgumentNullException.ThrowIfNull(ServiceProvider);

        var loggerFactory = ServiceProvider.GetRequiredService<ILoggerFactory>();
        ILogger logger = loggerFactory.CreateLogger(GetType());

        logger.LogInformation(
            "Flushing startup logs at {Timestamp:dd-MM-yyyy HH:mm:ss.fff zzz} | Startup +{Elapsed} ms.",
            DateTimeOffset.Now, startupStopwatch.ElapsedMilliseconds);

        while (delayedLogActions.Count > 0)
        {
            var action = delayedLogActions.Dequeue();

            try
            {
                action(logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "A delayed startup log action failed.");
            }
        }
    }

    protected virtual void ConfigureServices(IServiceCollection services)
    {
    }

    protected virtual void ConfigureApplication(TApplicationBuilder app)
    {
    }

    /// <summary>
    ///
    /// </summary>
    /// <typeparam name="TModule"></typeparam>
    /// <param name="module"></param>
    /// <exception cref="ArgumentException">
    /// If the provided module does not implement either <see cref="IServiceStartupModule"/> or <see cref="IApplicationStartupModule{TApplicationBuilder}"/>.
    /// Or if the module has already been registered - Fail Fast approach.
    /// </exception>
    protected void AddModule<TModule>(TModule module) where TModule : class
    {
        ArgumentNullException.ThrowIfNull(module);

        var wasRegistered = false;

        if (module is IServiceStartupModule serviceModule && !serviceModules.Contains(serviceModule))
        {
            serviceModules.Add(serviceModule);
            wasRegistered = true;
            QueueStartupLog($"Registered '{serviceModule.Name}' as Service Startup module.");
        }

        if (module is IApplicationStartupModule<TApplicationBuilder> applicationModule &&
            !applicationModules.Contains(applicationModule))
        {
            applicationModules.Add(applicationModule);
            wasRegistered = true;
            QueueStartupLog($"Registered '{applicationModule.Name}' as Application Startup module.");
        }

        if (!wasRegistered)
        {
            throw new ArgumentException(
                $"{typeof(TModule).Name} must implement {nameof(IServiceStartupModule)} " +
                $"and/or {nameof(IApplicationStartupModule<TApplicationBuilder>)}.", nameof(module));
        }
    }

    public void SetupServices(IServiceCollection? services = null)
    {
        QueueStartupLog($"Setting up services...");

        Services = services ?? new ServiceCollection();

        ConfigureServices(Services);

        foreach (IServiceStartupModule module in serviceModules)
        {
            QueueStartupLog($"Configuring services for: {module.Name}");
            module.ConfigureServices(Services);
            QueueStartupLog($"Configured services for: {module.Name}");
        }

        QueueStartupLog("Building service provider.");
        ServiceProvider = Services.BuildServiceProvider();
        QueueStartupLog("Service provider constructed.");
    }

    public TApplicationBuilder SetupApplication(TApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        QueueStartupLog($"Setting up application...");

        ConfigureApplication(app);

        foreach (var module in applicationModules)
        {
            QueueStartupLog($"Configuring Application for: {module.Name}");
            module.ConfigureApplication(app);
            QueueStartupLog($"Configured application for: {module.Name}");
        }

        QueueStartupLog("Application configuration completed.");
        return app;
    }
}
