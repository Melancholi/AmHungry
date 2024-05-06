using System.Reactive.Linq;
using ReactiveUI;
using System;
namespace AmHangryUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _contentViewModel;
    public LoginViewModel Login { get; }

    public MemberController _mc;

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
        _contentViewModel = Login;
    }

    public void Register()
    {
        LoginViewModel loginViewModel = new(_mc);
        UserHomeViewModel userHomeViewModel = new();

        loginViewModel.Register
            .Take(1)
            .Subscribe(_ => {
                string username = loginViewModel.Username;
                string password = loginViewModel.Password;

                

                Console.WriteLine("Username: " + username);
                Console.WriteLine("Password: " + password);
                
                ContentViewModel = userHomeViewModel;
            });
    }

    public void LogIn()
    {
        LoginViewModel loginViewModel = new(_mc);
        UserHomeViewModel userHomeViewModel = new();
        
        string username = loginViewModel.Username;
        string password = loginViewModel.Password;
        
        Console.WriteLine("Username: " + username);
        Console.WriteLine("Password: " + password);

        ContentViewModel = userHomeViewModel;
    }
}
