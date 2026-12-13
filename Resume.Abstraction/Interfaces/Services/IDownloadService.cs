using Microsoft.Extensions.Logging;
using Resume.Abstraction.Enums;

namespace Resume.Abstraction.Interfaces.Services;

public interface IDownloadService
{
    Task DownloadResumePdf(LanguageType language, Func<string, string, Task> downloadAction);
}
