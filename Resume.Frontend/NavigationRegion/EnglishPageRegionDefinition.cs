using Microsoft.Extensions.DependencyInjection;
using Resume.Abstraction.Enums;
using Resume.Abstraction.Interfaces.Services;
using Resume.Frontend.Abstraction;
using Resume.Frontend.Presentation;
using Resume.Frontend.Presentation.Pieces;

namespace Resume.Frontend.NavigationRegion;

public class EnglishPageRegionDefinition : IPageRegion, IDisposable
{
    private readonly ILogger<EnglishPageRegionDefinition> logger;

    private IServiceScope? scope;
    private UIElement? cachedControl;

    public EnglishPageRegionDefinition(ILogger<EnglishPageRegionDefinition> logger)
    {
        this.logger = logger;
    }

    public string DisplayName => "English";

    public LanguageType Language => LanguageType.ENGLISH;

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

            logger.LogInformation("Creating page: English {Frame}", nameof(StructureFrame));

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
