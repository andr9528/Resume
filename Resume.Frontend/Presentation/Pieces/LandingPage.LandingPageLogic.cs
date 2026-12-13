using Resume.Abstraction.Enums;
using Resume.Frontend.Presentation.Core;

namespace Resume.Frontend.Presentation.Pieces;

internal sealed partial class LandingPage
{
    private sealed class LandingPageLogic(LandingPageViewModel viewModel)
        : BaseLogic<LandingPageViewModel>(viewModel)
    {
        public async void DanishButtonClicked(object sender, RoutedEventArgs e)
        {
            await SelectLanguage(LanguageType.DANISH);
        }

        public async void EnglishButtonClicked(object sender, RoutedEventArgs e)
        {
            await SelectLanguage(LanguageType.ENGLISH);
        }

        private async Task SelectLanguage(LanguageType language)
        {
            if (ViewModel.IsNavigating)
            {
                return;
            }

            ViewModel.IsNavigating = true;

            try
            {
                await ViewModel.SelectLanguage(language);
            }
            finally
            {
                ViewModel.IsNavigating = false;
            }
        }
    }
}
