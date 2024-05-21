using System;
using ReactiveUI;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        public MemberController memberController;
        public AdminController adminController;
        public string _username = string.Empty;
        public string _password = string.Empty;
        public string _errorMessage = string.Empty;

        public User? User { get; private set; }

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

        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Login { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AdminLogin { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Register { get; }

        //Constructor
        public LoginViewModel(MemberController mc, AdminController ac)
        {
            memberController = mc;
            adminController = ac;

            //Return a boolean, True when the username and password isn't empty
            var loginEnabled = this.WhenAnyValue(
                x => x.Username,
                x => x.Password,
                (username, password) => !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password));

            Login = ReactiveCommand.Create(() => { }, loginEnabled);
            Register = ReactiveCommand.Create(() => { }, loginEnabled);
            AdminLogin = ReactiveCommand.Create(() => { }, loginEnabled);
        }

        public User RegisterUser()
        {
            memberController.CreateMember(Username, Password);
            User = memberController.GetMember(Username);
            return User;
        }

        public User LoginUser()
        {
            if (memberController.VerifyLogin(Username, Password))
            {
                User = memberController.GetMember(Username);
                return User;
            }
            else
            {
                throw new ArgumentException("Incorrect Username or Password");
            }
        }

        public User LoginAdmin()
        {
            if(adminController.VerifyLogin(Username, Password))
            {
                User = adminController.GetAdmin(Username);
                return User;
            }
            else
            {
                throw new ArgumentException("Incorrect Username or Password!");
            }
        }

        public void ShowError(string errorMsg)
        {
            ErrorMessage = errorMsg;
        }
    }
}
