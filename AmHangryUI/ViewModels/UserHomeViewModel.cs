using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class UserHomeViewModel : ViewModelBase
    {   
        public User? _loggedUser;

        public User? LoggedUser{
            get;
            set;
        }
        public UserHomeViewModel(User user){
            LoggedUser = user;
        }
    }
}