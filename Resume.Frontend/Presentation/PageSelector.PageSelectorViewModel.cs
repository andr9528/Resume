using Resume.Frontend.Abstraction;
using Resume.Frontend.Presentation.Pieces;

namespace Resume.Frontend.Presentation;

public sealed partial class PageSelector
{
    private sealed class PageSelectorViewModel
    {
        public List<IPageRegion> Regions { get; set; } = [];
        public Dictionary<IPageRegion, UIElement> RegionControls { get; set; } = [];

        public LandingPage? LandingPage { get; set; }

        public ListView MenuList { get; set; } = null!;
        public Grid ContentHost { get; set; } = null!;
        public Frame PaneFrame { get; set; } = null!;
    }
}
