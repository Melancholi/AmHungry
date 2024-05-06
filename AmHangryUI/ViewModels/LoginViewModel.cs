using ReactiveUI;
using System;
using System.Reactive;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {   
        public MemberController _mc;
        public string _username = string.Empty;
        public string _password = string.Empty;
        public string _errorMessage = string.Empty;

        public string ErrorMessage{
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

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

            LogIn = ReactiveCommand.Create(() => {
             }, loginEnabled);
            Register = ReactiveCommand.Create(() => { 
            }, loginEnabled);
        }

        public User? User { get; private set;}

        public User RegisterUser(){
             _mc.CreateMember(Username, Password);
            Member member = _mc.GetMember(Username);
            return member;
        }

        public User LoginUser(){
            if(_mc.VerifyLogin(Username, Password)){
                Member member = _mc.GetMember(Username);
                return member;
            }
            else {
                throw new ArgumentException();
            }
        }

        public void ShowError(){
            ErrorMessage = "Invalid Username or password!";
        }
    }
}