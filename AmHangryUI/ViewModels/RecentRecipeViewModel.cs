using UserNameSpace;

namespace AmHangryUI.ViewModels;

public class RecentRecipeViewModel : ViewModelBase
{
    private Member _loggedUser;
    private string _recentRecipeList;

    public Member LoggedUser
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

    public string RecentRecipeList
    {
        get
        {
            return _recentRecipeList;
        }
        set
        {
            _recentRecipeList = value;
        }
    }

    public RecentRecipeViewModel(Member loggedUser)
    {
        _loggedUser = loggedUser;
        _recentRecipeList = LoggedUser.ListRecentSearches();
    }
}