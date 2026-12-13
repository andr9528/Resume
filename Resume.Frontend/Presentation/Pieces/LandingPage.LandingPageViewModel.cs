using Resume.Abstraction.Enums;

namespace Resume.Frontend.Presentation.Pieces;

internal sealed partial class LandingPage
{
    private sealed class LandingPageViewModel(Func<LanguageType, Task> selectLanguage)
    {
        public Func<LanguageType, Task> SelectLanguage { get; } = selectLanguage;
        public bool IsNavigating { get; set; }
    }
}
