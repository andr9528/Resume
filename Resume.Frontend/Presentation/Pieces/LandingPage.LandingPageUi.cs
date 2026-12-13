using Resume.Frontend.Extensions;
using Resume.Frontend.Presentation.Core;

namespace Resume.Frontend.Presentation.Pieces;

internal sealed partial class LandingPage
{
    private sealed class LandingPageUi(LandingPageLogic logic, LandingPageViewModel viewModel)
        : BaseUi<LandingPageLogic, LandingPageViewModel>(logic, viewModel)
    {
        protected override void ConfigureGrid(Grid grid)
        {
            grid.HorizontalAlignment = HorizontalAlignment.Stretch;
            grid.VerticalAlignment = VerticalAlignment.Stretch;
            grid.Margin = new Thickness(24);
            grid.ColumnSpacing = 16;
            grid.RowSpacing = 16;

            grid.DefineRows(GridUnitType.Star, 1).DefineRows(GridUnitType.Auto, 1, 1, 1, 1)
                .DefineRows(GridUnitType.Star, 1);

            grid.DefineColumns(GridUnitType.Star, 1).DefineColumns(GridUnitType.Auto, 1, 1)
                .DefineColumns(GridUnitType.Star, 1);
        }

        protected override void AddControlsToGrid(Grid grid)
        {
            grid.Children.Add(CreateHeading().SetRow(1).SetColumn(1, 2));
            grid.Children.Add(CreateSubtitle().SetRow(2).SetColumn(1, 2));
            grid.Children.Add(CreateIntroduction().SetRow(3).SetColumn(1, 2));

            grid.Children.Add(CreateLanguageButton("Dansk", Logic.DanishButtonClicked).SetRow(4).SetColumn(1));

            grid.Children.Add(CreateLanguageButton("English", Logic.EnglishButtonClicked).SetRow(4).SetColumn(2));
        }

        private TextBlock CreateHeading()
        {
            return new TextBlock
            {
                Text = "André Steenhoff Madsen",
                FontSize = 36,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
            };
        }

        private TextBlock CreateSubtitle()
        {
            return new TextBlock
            {
                Text = "Software Developer",
                FontSize = 24,
                TextAlignment = TextAlignment.Center,
            };
        }

        private TextBlock CreateIntroduction()
        {
            return new TextBlock
            {
                Text = "Welcome to my online resume.\n" + "Please select your preferred language.",
                FontSize = 18,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 16, 0, 16),
            };
        }

        private Button CreateLanguageButton(string text, RoutedEventHandler clickHandler)
        {
            var button = new Button
            {
                Content = text,
                FontSize = 24,
                MinHeight = 80,
                MinWidth = 160,
                Padding = new Thickness(24, 16, 24, 16),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                Background = new SolidColorBrush(Color.FromArgb(255, 32, 32, 32)),
                Foreground = new SolidColorBrush(Colors.White),
                CornerRadius = new CornerRadius(8),
            };

            button.Click += clickHandler;

            return button;
        }
    }
}
