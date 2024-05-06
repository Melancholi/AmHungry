using System.Reactive.Linq;
using ReactiveUI;
using System;
using UserNameSpace;
namespace AmHangryUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _contentViewModel;
    public LoginViewModel Login { get; }
    public MemberController _mc;

    public User? loggedUser;
    public ViewModelBase ContentViewModel
    {
        get => _contentViewModel;
        private set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
    }

    public MainWindowViewModel()
    {
        RecipeContext rc = new RecipeContext();
        _mc = new MemberController(rc);
        Login = new LoginViewModel(_mc);
        ContentViewModel = Login;
        Login.Register.Subscribe(_ => {
           try{
            HomePage(Login.RegisterUser());
           } catch(ArgumentException){
            Login.ShowError();
           }
            
        });
        Login.LogIn.Subscribe(_ => {
            try{
                HomePage(Login.LoginUser());
            } catch(ArgumentException){
                Login.ShowError();
                ContentViewModel = Login;
            }
        });
    }
    
    public void HomePage(User currentUser){
        ContentViewModel = new UserHomeViewModel(currentUser);
        loggedUser = currentUser;
    }
}
