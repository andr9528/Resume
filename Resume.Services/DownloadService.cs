using Microsoft.Extensions.Logging;
using Resume.Abstraction.Enums;
using Resume.Abstraction.Interfaces.Services;

namespace Resume.Services;

public class DownloadService : IDownloadService
{
    private const string DANISH_PDF = "Resume - Dansk - André Steenhoff Madsen.pdf";
    private const string ENGLISH_PDF = "Resume - English - André Steenhoff Madsen.pdf";
    private readonly ILogger<DownloadService> logger;

    public DownloadService(ILogger<DownloadService> logger)
    {
        this.logger = logger;
    }

    /// <inheritdoc />
    /// <inheritdoc />
    public async Task DownloadResumePdf(LanguageType language, Func<string, string, Task> downloadAction)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(downloadAction);

            string fileName = language switch
            {
                LanguageType.DANISH => DANISH_PDF,
                LanguageType.ENGLISH => ENGLISH_PDF,
                var _ => throw new ArgumentException("Received an unexpected language when requesting download."),
            };

            logger.LogInformation("Downloading: {FileName}", fileName);

            var relativeUrl = $"Pdfs/{Uri.EscapeDataString(fileName)}";

            logger.LogInformation("Executing download action. RelativeUrl: {RelativeUrl}, FileName: {FileName}",
                relativeUrl, fileName);

            await downloadAction(relativeUrl, fileName);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Caught exception while attempting to download pdf.");
            throw;
        }
    }
}
