using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class UserHomeViewModel : ViewModelBase
    {   
        private User? _loggedUser;

        public User? LoggedUser{
            get;
            set;
        }

        private string _username = null!;

        public string Username 
        {
            get => _username;
            set => _username = value;
        }

        public UserHomeViewModel(User user){
            LoggedUser = user;
            Username = user.Username;
        }
    }
}