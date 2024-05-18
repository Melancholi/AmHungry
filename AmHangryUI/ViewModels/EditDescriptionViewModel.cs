using ReactiveUI;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class EditDescriptionViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private User _loggedUser;
        public EditDescriptionViewModel(MemberController memberController, User loggedUser)
        {
            _memberController = memberController;
            _loggedUser = loggedUser;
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

        public void UpdateUserDescription(string newUsername)
        {
            _memberController.UpdateUserDescription( newUsername, (Member)LoggedUser);
        }
    }
}


