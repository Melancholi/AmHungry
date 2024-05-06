namespace AmHangryUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _contentViewModel;
    public MainWindowViewModel()
    {
        RecipeContext rc = new RecipeContext();
        var memberController = new MemberController(rc);

        _contentViewModel = new LoginViewModel(memberController);
    }
}
