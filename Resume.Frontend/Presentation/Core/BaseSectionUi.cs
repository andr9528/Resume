using Resume.Abstraction.Interfaces.Services;

namespace Resume.Frontend.Presentation.Core;

public abstract class BaseSectionUi<TLogic, TViewModel> : BaseUi<TLogic, TViewModel>
    where TLogic : class where TViewModel : class
{
    protected BaseSectionUi(TLogic logic, TViewModel viewModel, IEntityService entityService)
        : base(logic, viewModel)
    {
        EntityService = entityService;
    }

    protected IEntityService EntityService { get; }
}
