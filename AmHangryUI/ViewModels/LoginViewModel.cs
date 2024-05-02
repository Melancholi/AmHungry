
using System.Collections.Generic;
using System.Reactive;
using AmHangryUI.DataModel;
using ReactiveUI;

namespace AmHangryUI.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        public string _username = string.Empty;
        public string _password = string.Empty;

        public string Username
        {
            get => _username;
            set => this.RaiseAndSetIfChanged(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => this.RaiseAndSetIfChanged(ref _password, value);
        }

        public ReactiveCommand<Unit, LoginItem> LogInCommand { get; }
        public ReactiveCommand<Unit, LoginItem> RegisterCommand { get; }


        public LoginViewModel()
        {
            var isValidObservable = this.WhenAnyValue(
                x => x.Username,
                x => x.Password,
                (username, password) => !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password));
            LogInCommand = ReactiveCommand.Create(
                () => 
                new LoginItem { username = Username, password = Password}
                , isValidObservable);
            RegisterCommand = ReactiveCommand.Create(
                () => 
                new LoginItem { username = Username, password = Password}
                , isValidObservable);
        }
    }
}