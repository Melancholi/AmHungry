using ReactiveUI;

namespace AmHangryUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _contentViewModel;

    public ViewModelBase ContentViewModel
    {
        get => _contentViewModel;
        private set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
    }


    public MainWindowViewModel()
    {
        RecipeContext rc = new RecipeContext();
        var memberController = new MemberController(rc);

        ContentViewModel = new LoginViewModel(memberController);
    }
}
