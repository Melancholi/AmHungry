using AmHangryUI.DataModel;
using ReactiveUI;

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

    public void LogIn()
    {
        ContentViewModel = new UserHomeViewModel();
    }

    public void Register()
    {
        // View Model For Register
    }
}
