using Resume.Abstraction.Interfaces.Services;
using Resume.Frontend.Abstraction;
using Resume.Frontend.NavigationRegion;
using Resume.Models.Frontend;
using Resume.Services;
using Resume.Startup;
using Resume.Startup.Modules;

namespace Resume.Frontend;

public class UnoStartup : ModularStartup<IApplicationBuilder>
{
    public UnoStartup()
    {
        QueueStartupLog("Uno startup constructor entered.");
        AddModule(new LoggingStartupModule(new[]
        {
            LogTarget.BROWSER_CONSOLE,
        }));
        QueueStartupLog("Uno startup constructor completed.");
    }

    protected override void ConfigureServices(IServiceCollection services)
    {
        QueueStartupLog("Configuring Uno services.");
        base.ConfigureServices(services);

        // Business Logic Services
        services.AddScoped<ILocaleService, LocaleService>();
        services.AddScoped<IEntityService, EntityService>();
        services.AddSingleton<IDownloadService, DownloadService>();

        // Language Regions
        services.AddSingleton<IPageRegion, DanishPageRegionDefinition>();
        services.AddSingleton<IPageRegion, EnglishPageRegionDefinition>();
        QueueStartupLog("Uno services configured.");
    }

    /// <inheritdoc />
    protected override void ConfigureApplication(IApplicationBuilder app)
    {
        QueueStartupLog("Configuring Uno application.");
        base.ConfigureApplication(app);

#if DEBUG
        app.Configure(host => host.UseEnvironment(Environments.Development));
#endif

        app.Configure(host => host.UseConfiguration(configure: ConfigureConfigurationSource));
        QueueStartupLog("Uno application configuration registered.");
    }

    private IHostBuilder ConfigureConfigurationSource(IConfigBuilder configBuilder)
    {
        return configBuilder.EmbeddedSource<App>().Section<AppConfig>();
    }
}
