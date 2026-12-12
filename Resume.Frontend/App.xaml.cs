using Resume.Frontend.Styles;
using Uno.Resizetizer;
using MainPage = Resume.Frontend.MainPage;
using UnhandledExceptionEventArgs = Microsoft.UI.Xaml.UnhandledExceptionEventArgs;

namespace Resume.Frontend;

public partial class App : Application
{
    private ILogger<App>? logger;

    /// <summary>
    /// Initializes the singleton application object. This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        UnhandledException += OnUnhandledException;

        InitializeComponent();
        RequestedTheme = ApplicationTheme.Light;
    }

    protected Window? MainWindow { get; private set; }
    protected IHost? Host { get; private set; }
    public static UnoStartup Startup { get; private set; } = null!;

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
            Startup = new UnoStartup();

            // Load WinUI Resources
            Resources.Build(r => r.Merged(new XamlControlsResources()));

            // Load Uno.UI.Toolkit and Material Resources
            Resources.Build(r => r.Merged(
                new MaterialToolkitTheme(new ColorPaletteOverride(), new MaterialFontsOverride())));

            IApplicationBuilder builder = this.CreateBuilder(args);

            Startup.SetupApplication(builder).Configure(host =>
                host.ConfigureServices(collection => Startup.SetupServices(collection)));

            MainWindow = builder.Window;

            //#if DEBUG
            //            MainWindow.UseStudio();
            //#endif

            MainWindow.SetWindowIcon();

            Host = builder.Build();

            logger = Host.Services.GetRequiredService<ILogger<App>>();

            ActivateStartingWindow(MainWindow);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"[Startup ERROR] Application launch failed: {exception}");
            throw;
        }
    }

    private void OnUnhandledException(object sender, UnhandledExceptionEventArgs args)
    {
        if (logger is null)
        {
            Console.WriteLine($"[Application ERROR] Unhandled exception: {args.Exception}");
            return;
        }

        logger.LogCritical(args.Exception, "Unhandled application exception");
    }

    private void ActivateStartingWindow(Window mainWindow)
    {
        if (mainWindow.Content is not Frame rootFrame)
        {
            rootFrame = new Frame();
            mainWindow.Content = rootFrame;
        }

        if (rootFrame.Content == null)
        {
            rootFrame.Navigate(typeof(MainPage));
        }

        Startup.FlushStartupLogs();

        mainWindow.Activate();
    }
}
