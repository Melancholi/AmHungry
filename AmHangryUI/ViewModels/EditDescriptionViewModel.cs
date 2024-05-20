using System.Reflection.Metadata;
using ReactiveUI;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class EditDescriptionViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private User _loggedUser;

        private string _description = string.Empty;

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> ExcecuteUpdateUsername { get; }

        public string Description
        {
            get => _description;
            set => this.RaiseAndSetIfChanged(ref _description, value);
        }
        
        public EditDescriptionViewModel(MemberController memberController, User loggedUser)
        {
            _memberController = memberController;
            _loggedUser = loggedUser;

            var isValidObservable = this.WhenAnyValue(x => x.Description, x => !string.IsNullOrEmpty(x));
            ExcecuteUpdateUsername = ReactiveCommand.Create(() => { UpdateDescription(); }, isValidObservable);
        }

        public void UpdateDescription()
        {
            MemberController.UpdateUserDescription(Description, (Member)LoggedUser);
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

        public void UpdateUserDescription(string newDescription)
        {
            _memberController.UpdateUserDescription( newDescription, (Member)LoggedUser);
        }
    }
}


