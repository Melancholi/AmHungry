using UserNameSpace;

namespace AmHangryUI.ViewModels;
public class UserHomeViewModel : ViewModelBase
{   
    private string _username = null!;

    public string Username 
    {
        get => _username;
        set => _username = value;
    }

    public UserHomeViewModel(User user){
        Username = user.Username;
    }
}
