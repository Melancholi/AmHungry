using System.Collections.ObjectModel;
using UserNameSpace;

namespace AmHangryUI.ViewModels;

public class RecentRecipeViewModel : ViewModelBase
{
    private Member _loggedUser;
    public ObservableCollection<Recipe> RecentRecipeList  { get; set; }

    private string _message = null!;

    public string Message
    {
        get { return _message; }
        set { _message = value; }
    }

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

    public RecentRecipeViewModel(Member loggedUser)
    {
        _loggedUser = loggedUser;
        List<Recipe> recipes = new List<Recipe>();
        List<RecentRecipeSearch> rrc = loggedUser.RecentRecipeSearches;
        foreach(RecentRecipeSearch rc in rrc)
        {
            recipes.Add(rc.Recipe);
        }
        RecentRecipeList = new ObservableCollection<Recipe>(recipes);
        if(RecentRecipeList.Count() == 0)
        {
            Message = "Your Recent Recipe List Is Empty! Go Search!";
        }
    }
}