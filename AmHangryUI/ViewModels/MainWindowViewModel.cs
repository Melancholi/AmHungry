using System.Reactive.Linq;
using ReactiveUI;
using System;
namespace AmHangryUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _contentViewModel;
    public LoginViewModel Login { get; }

    public ViewModelBase ContentViewModel
    {
        get => _contentViewModel;
        private set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
    }

    public MainWindowViewModel()
    {
        Login = new LoginViewModel();
        _contentViewModel = Login;
    }

    public void Register()
    {
        LoginViewModel loginViewModel = new();
        UserHomeViewModel userHomeViewModel = new();

        loginViewModel.RegisterCommand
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
        LoginViewModel loginViewModel = new();
        UserHomeViewModel userHomeViewModel = new();
        
        string username = loginViewModel.Username;
        string password = loginViewModel.Password;
        
        Console.WriteLine("Username: " + username);
        Console.WriteLine("Password: " + password);

        ContentViewModel = userHomeViewModel;
    }
}
