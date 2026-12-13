using Resume.Abstraction.Enums;

namespace Resume.Frontend.Presentation.Pieces;

internal sealed partial class LandingPage : Border
{
    public LandingPage(Func<LanguageType, Task> selectLanguage)
    {
        ArgumentNullException.ThrowIfNull(selectLanguage);

        DataContext = new LandingPageViewModel(selectLanguage);

        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;

        var logic = new LandingPageLogic(ViewModel);
        var ui = new LandingPageUi(logic, ViewModel);

        Child = ui.CreateContentGrid();
    }

    private LandingPageViewModel ViewModel => (LandingPageViewModel) DataContext;
}
