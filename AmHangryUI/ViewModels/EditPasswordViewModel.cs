using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ReactiveUI;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class EditPasswordViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private User _loggedUser;

        private string _message = string.Empty;

        public string Message
        {
            get => _message;
            set => this.RaiseAndSetIfChanged(ref _message, value);
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set => this.RaiseAndSetIfChanged(ref _password, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> ExcecuteUpdatePassword { get; }
        private string description = string.Empty;
        public string Description
        {
            get => description;
            set => this.RaiseAndSetIfChanged(ref description, value);
        }
        public EditPasswordViewModel(MemberController memberController, User loggedUser)
        {
            _memberController = memberController;
            _loggedUser = loggedUser;

            var isValidObservable = this.WhenAnyValue(x => x.Password, x => !string.IsNullOrEmpty(x));
            ExcecuteUpdatePassword = ReactiveCommand.Create(() => { UpdatePassword(); }, isValidObservable);
        }

        public void UpdatePassword()
        {
            Message = "";
            try
            {
                MemberController.UpdatePassword(Password, (Member)LoggedUser);
                Message = "Password updated";
            }
            catch (ArgumentException e)
            {
                Message = e.Message;
            }
        }

        public User LoggedUser
        {
            get
            {
                return _loggedUser;
            }
            set
            {
                _loggedUser = value;
            }
        }

        public MemberController MemberController
        {
            get
            {
                return _memberController;
            }
            set
            {
                _memberController = value;
            }
        }


    }
}


