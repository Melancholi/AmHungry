using Avalonia;
using ReactiveUI;

namespace AmHangryUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public ViewModelBase _contentViewModel;
    public MemberController memberController;

    public ViewModelBase ContentViewModel
    {
        get => _contentViewModel;
        private set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
    }


    public MainWindowViewModel()
    {
        RecipeContext rc = new RecipeContext();
        memberController = new MemberController(rc);

        LoginViewModel loginViewModel = new LoginViewModel(memberController);
        loginViewModel.Login.Subscribe( => { MainPage();});
        ContentViewModel = loginViewModel;
    }

    public void MainPage(){
        _contentViewModel = new MainPageViewModel();
    }
}
