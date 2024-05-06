using ReactiveUI;
using System.Reactive;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {   
        public MemberController _mc;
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

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> LogIn { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Register { get; }

        public LoginViewModel(MemberController mc)
        {
            _mc = mc;
            var loginEnabled = this.WhenAnyValue(
                x => x.Username,
                x => x.Password,
                (username, password) => !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password));

            LogIn = ReactiveCommand.Create(() => { }, loginEnabled);
            Register = ReactiveCommand.Create(() => { }, loginEnabled);
        }

        public User? User { get; private set;}

        // public User RegisterUser(){
        //     this.User = new Member(Username, Password);
        //     return this.User;
        // }

        // public User LoginUser(){
        //     this.User = new User(Username, Password);
        //     return this.User;
        // }
    }
}