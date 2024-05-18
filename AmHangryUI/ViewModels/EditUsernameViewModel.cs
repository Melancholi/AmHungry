using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ReactiveUI;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class EditUsernameViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private User _loggedUser;

        private string _username;
        public string Username
        {
            get => _username;
            set => this.RaiseAndSetIfChanged(ref _username, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> ExcecuteUpdateUsername { get; }
        private string description;
        public string Description
        {
            get => description;
            set => this.RaiseAndSetIfChanged(ref description, value);
        }
        public EditUsernameViewModel(MemberController memberController, User loggedUser)
        {
            _memberController = memberController;
            _loggedUser = loggedUser;

            var isValidObservable = this.WhenAnyValue(x => x.Username, x => !string.IsNullOrEmpty(x));
            ExcecuteUpdateUsername = ReactiveCommand.Create(() => { updateandshowprofile(); }, isValidObservable);
        }

        public void updateandshowprofile()
        {
            MemberController.UpdateUserName(Username, (Member)LoggedUser);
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

        public void UpdateUsername(string newUsername)
        {
            MemberController.UpdateUserName(newUsername, (Member)LoggedUser);
        }
    }
}


