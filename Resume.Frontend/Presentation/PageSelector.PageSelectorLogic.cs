using System.Diagnostics;
using System.Threading;
using Resume.Abstraction.Enums;
using Resume.Abstraction.Interfaces.Services;
using Resume.Frontend.Abstraction;
using Resume.Frontend.Presentation.Core;
using Uno.Foundation;

namespace Resume.Frontend.Presentation;

public sealed partial class PageSelector
{
    private sealed class PageSelectorLogic : BaseLogic<PageSelectorViewModel>
    {
        private readonly IServiceProvider serviceProvider;
        private readonly IDownloadService downloadService;
        private readonly ILogger<PageSelector> logger;
        private readonly Stopwatch startupStopwatch = Stopwatch.StartNew();
        private IPageRegion? selectedRegion;
        private readonly SemaphoreSlim regionLoadGate = new(1, 1);
        private int selectionVersion;
        private const int PRELOAD_DELAY_MS = 100;
        private const int SPLASH_SCREEN_POLL_INTERVAL_MS = 50;
        private const int SPLASH_SCREEN_TIMEOUT_MS = 10000;

        public PageSelectorLogic(
            PageSelectorViewModel viewModel, IServiceProvider serviceProvider, IDownloadService downloadService,
            ILogger<PageSelector> logger) : base(viewModel)
        {
            this.serviceProvider = serviceProvider;
            this.downloadService = downloadService;
            this.logger = logger;
            LogStartup("Page selector logic constructed.");
        }

        private async Task PreloadRegions()
        {
            var stopwatch = Stopwatch.StartNew();

            LogStartup("Preloading started.");

            foreach (IPageRegion region in ViewModel.Regions)
            {
                await WaitForPreload(PRELOAD_DELAY_MS);

                try
                {
                    LogStartup($"Preload requested for {region.DisplayName}.");

                    await EnsureRegionLoaded(region);
                }
                catch (Exception e)
                {
                    logger.LogError(e, "Exception thrown while preloading region '{Region}'.", region.DisplayName);
                }
            }

            LogStartup($"Preloading pass completed in {stopwatch.ElapsedMilliseconds} ms.");
        }

        private async Task WaitForPreload(int delay)
        {
            var stopwatch = Stopwatch.StartNew();

            await Task.Delay(delay);

            logger.LogDebug("Preload delay completed in {Elapsed} ms (requested {Requested} ms).",
                stopwatch.ElapsedMilliseconds, delay);
        }

        private async Task EnsureRegionLoaded(IPageRegion region)
        {
            await regionLoadGate.WaitAsync();

            try
            {
                if (!ViewModel.RegionControls.ContainsKey(region))
                {
                    await LoadRegion(region);
                }
            }
            finally
            {
                regionLoadGate.Release();
            }
        }

        private async Task LoadRegion(IPageRegion region)
        {
            var stopwatch = Stopwatch.StartNew();
            LogStartup($"Constructing region {region.DisplayName}.");
            UIElement control = await region.CreateControl(serviceProvider);

            control.Opacity = 0;
            control.IsHitTestVisible = false;

            ViewModel.ContentHost.Children.Add(control);
            ViewModel.RegionControls.Add(region, control);

            logger.LogInformation("Loaded region '{Region}' in {Elapsed} ms.", region.DisplayName,
                stopwatch.ElapsedMilliseconds);
        }

        private void ShowRegion(IPageRegion region)
        {
            foreach ((IPageRegion key, UIElement control) in ViewModel.RegionControls)
            {
                bool isSelected = key == region;

                control.Opacity = isSelected ? 1 : 0;
                control.IsHitTestVisible = isSelected;
            }

            selectedRegion = region;
            ViewModel.MenuList.SelectedItem = region;

            if (ViewModel.LandingPage is not null)
            {
                ViewModel.ContentHost.Children.Remove(ViewModel.LandingPage);
                ViewModel.LandingPage = null;
            }
        }

        public async void MenuListItemClicked(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is IPageRegion region)
            {
                await SelectLanguage(region.Language);
            }
        }

        public async Task SelectLanguage(LanguageType language)
        {
            int version = ++selectionVersion;
            var stopwatch = Stopwatch.StartNew();

            try
            {
                IPageRegion? region = ViewModel.Regions.FirstOrDefault(region => region.Language == language);

                if (region is null)
                {
                    return;
                }

                await EnsureRegionLoaded(region);

                if (version == selectionVersion)
                {
                    ShowRegion(region);
                    logger.LogInformation("Selected region '{Region}' in {Elapsed} ms.", region.DisplayName,
                        stopwatch.ElapsedMilliseconds);
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, "Exception thrown while attempting to change language.");
            }
        }

        internal async void DownloadButtonClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                if (selectedRegion == null)
                {
                    return;
                }

                await downloadService.DownloadResumePdf(selectedRegion.Language, DownloadAction);
            }
            catch (Exception exe)
            {
                logger.LogError(exe, "Exception thrown while attempting to download Pdf.");
            }
        }

        private Task DownloadAction(string url, string fileName)
        {
#if __WASM__
            string packageBase = GetPackageBase();
            string fullUrl = BuildFullUrl(packageBase, url);

            logger.LogInformation("Download Url: {Url}", url);
            logger.LogInformation("Download FileName: {FileName}", fileName);
            logger.LogInformation("Download PackageBase: {PackageBase}", packageBase);
            logger.LogInformation("Download FullUrl: {FullUrl}", fullUrl);

            string safeFullUrl = ToJavaScriptString(fullUrl);
            string safeName = ToJavaScriptString(fileName);

            WebAssemblyRuntime.InvokeJS($$"""
                                          const link = document.createElement('a');
                                          link.href = {{safeFullUrl}};
                                          link.download = {{safeName}};
                                          document.body.appendChild(link);
                                          link.click();
                                          document.body.removeChild(link);
                                          """);
#endif

            return Task.CompletedTask;
        }

        private string ToJavaScriptString(string value)
        {
            return "'" + value.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", "\\r").Replace("\n", "\\n") +
                   "'";
        }

        private string BuildFullUrl(string packageBase, string relativeUrl)
        {
            if (string.IsNullOrWhiteSpace(packageBase))
            {
                logger.LogWarning("Package base was empty. Falling back to relative URL: {RelativeUrl}", relativeUrl);

                return relativeUrl;
            }

            return new Uri(new Uri(packageBase), relativeUrl).ToString();
        }

        private string GetPackageBase()
        {
            var packageBase = "";

#if __WASM__
            packageBase = WebAssemblyRuntime.InvokeJS("""
                                                      (() => {
                                                          const packageResource = performance
                                                              .getEntriesByType("resource")
                                                              .map(x => new URL(x.name))
                                                              .find(x => x.pathname.includes("/package_"));

                                                          if (!packageResource) {
                                                              return "";
                                                          }

                                                          const packageSegmentIndex = packageResource.pathname
                                                              .split("/")
                                                              .findIndex(x => x.startsWith("package_"));

                                                          const packagePath = packageResource.pathname
                                                              .split("/")
                                                              .slice(0, packageSegmentIndex + 1)
                                                              .join("/") + "/";

                                                          return packageResource.origin + packagePath;
                                                      })()
                                                      """);
#endif

            return packageBase;
        }

        private void LogStartup(string message)
        {
            logger.LogDebug("[Page selector +{Elapsed} ms] {Message}", startupStopwatch.ElapsedMilliseconds, message);
        }

        public void Initialize()
        {
            LogStartup("Page selector initialized; waiting for ContentHost.Loaded.");
            ViewModel.ContentHost.Loaded += ContentHostLoaded;
        }

        private async void ContentHostLoaded(object sender, RoutedEventArgs e)
        {
            ViewModel.ContentHost.Loaded -= ContentHostLoaded;

            LogStartup("ContentHost loaded.");

            try
            {
                if (await WaitForSplashScreen())
                {
                    await PreloadRegions();
                }
            }
            catch (Exception exe)
            {
                logger.LogError(exe, "Exception thrown during deferred preloading.");
            }
        }

        private bool IsSplashScreenVisible()
        {
#if __WASM__
    return WebAssemblyRuntime.InvokeJS("""
                                       document.querySelector("#uno-body .uno-loader") !== null
                                       """) == "true";
#else
            return false;
#endif
        }

        private async Task<bool> WaitForSplashScreen()
        {
            var stopwatch = Stopwatch.StartNew();

            LogStartup("Waiting for splash screen dismissal.");

            while (IsSplashScreenVisible())
            {
                if (stopwatch.ElapsedMilliseconds >= SPLASH_SCREEN_TIMEOUT_MS)
                {
                    logger.LogWarning("Timed out waiting for splash screen dismissal.");
                    return false;
                }

                await Task.Delay(SPLASH_SCREEN_POLL_INTERVAL_MS);
            }

            LogStartup($"Splash screen dismissed after {stopwatch.ElapsedMilliseconds} ms.");

            return true;
        }
    }
}
