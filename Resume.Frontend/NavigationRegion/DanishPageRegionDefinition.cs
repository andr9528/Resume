using Microsoft.Extensions.DependencyInjection;
using Resume.Abstraction.Enums;
using Resume.Abstraction.Interfaces.Services;
using Resume.Frontend.Abstraction;
using Resume.Frontend.Presentation;
using Resume.Frontend.Presentation.Pieces;

namespace Resume.Frontend.NavigationRegion;

public class DanishPageRegionDefinition : IPageRegion, IDisposable
{
    private readonly ILogger<DanishPageRegionDefinition> logger;

    private IServiceScope? scope;
    private UIElement? cachedControl;

    public DanishPageRegionDefinition(ILogger<DanishPageRegionDefinition> logger)
    {
        this.logger = logger;
    }

    public string DisplayName => "Dansk";

    public LanguageType Language => LanguageType.DANISH;

    public IconElement Icon => new SymbolIcon(Symbol.Flag);

    public async Task<UIElement> CreateControl(IServiceProvider services)
    {
        if (cachedControl != null)
        {
            return cachedControl;
        }

        IServiceScope regionScope = services.CreateScope();

        try
        {
            IServiceProvider scopedServices = regionScope.ServiceProvider;

            var localeService = scopedServices.GetRequiredService<ILocaleService>();

            await localeService.SetLanguage(Language);

            logger.LogInformation("Creating page: Danish {Frame}", nameof(StructureFrame));

            cachedControl = ActivatorUtilities.CreateInstance<StructureFrame>(scopedServices);

            scope = regionScope;

            return cachedControl;
        }
        catch (Exception e)
        {
            regionScope.Dispose();

            logger.LogError(e, "Exception caught when creating page '{Page}'", DisplayName);

            throw;
        }
    }

    public void Dispose()
    {
        scope?.Dispose();
    }
}
