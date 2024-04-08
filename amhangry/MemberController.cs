using System.Formats.Asn1;
using UserNameSpace;

public class MemberController : UserController{
    private List<Member> _members;
    private Member _currentMember;

    private IConsole _writer;
    public MemberController(List<Member> members, IConsole writer){
        _members = members;
        _writer = writer;
    }

    public IConsole Writer{
        get{
            return _writer;
        }
        set{
            _writer = value;
        }
    }

    public List<Member> Members{
        get {return _members;}
        set {_members = value;}
    }
    
    public Member CurrentMember{
        get {return _currentMember;}
        set {_currentMember = value;}
    }

     public void AddFavRecipe(Recipe recipe){
        if (_currentMember.FavoriteRecipes != null){
            foreach (Recipe favRecipe in _currentMember.FavoriteRecipes)
            {
                if (favRecipe.Equals(recipe))
                {
                    throw new ArgumentException("Recipe already exists in favorite list");
                }
            }
        }
        _currentMember.FavoriteRecipes.Add(recipe);
    }

    public void CreateMember(string username, string password)
    {
        try
        {
            _members.Add(new Member(username, password));
            _writer.WriteLine("Member account created successfully!");
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to create a member account");
            Console.WriteLine(e.Message);
        }
    }

    public void DeleteAFavRecipe(Recipe recipe){
        if (_currentMember.FavoriteRecipes != null){
            foreach (Recipe favRecipe in _currentMember.FavoriteRecipes)
            {
                if (favRecipe.Equals(recipe))
                {
                    throw new ArgumentException("Recipe already exists in favorite list");
                }
            }
        }
        _currentMember.FavoriteRecipes.Remove(recipe);
    }
    public void DeleteMyAccount()
    {
        _members.Remove(_currentMember);
        Console.WriteLine("Deleted your account successfully!"); //makes it so it logs out? or do it in another class
    }

    public void ListFavoriteRecipes(){
        Console.Clear();
        Console.WriteLine(String.Format("\n------ Favorites of {0} ------\n",_currentMember.Username));
        Console.WriteLine(_currentMember.ListFavorite());
    }

    public void ListOwnedRecipes(){
        Console.Clear();
        Console.WriteLine(String.Format("\n------ Owned By {0} ------\n",_currentMember.Username));
        Console.WriteLine(_currentMember.ListOwnedRecipe());
    }
    public void ListRecentSearches(){
        Console.Clear();
        Console.WriteLine(String.Format("\n------ Search History of {0} ------\n",_currentMember.Username));
        Console.WriteLine("-- Most Recent to Oldest --\n");
        Console.WriteLine(_currentMember.ListRecentSearches());
    }

    //Remove user's personal description
    public void RemoveMemberDescription(){
        _currentMember.UserDescription = "This user's description is empty. Update it to add information!"; //Change if description is silly.
        _writer.WriteLine("Removed the description successfully!");
    }

    //Remove user's profile picture
    public void RemoveProfilePicture(){
        _currentMember.ProfilePicture = "placeholder, this will be a default pfp."; //change this so it sets a default pfp.
        _writer.WriteLine("Removed the profile picture successfully!");
    }

    public void UpdatePassword(string newPassword)
    {
        try
        {
            _currentMember.Password = newPassword;
            _writer.WriteLine("Password changed successfully! Do NOT share with anyone.");
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update password");
            Console.WriteLine(e.Message);
        }
    }

    public void UpdateProfilePicture(string newProfilePicture)
    {
        try
        {
            _currentMember.ProfilePicture = newProfilePicture;
            _writer.WriteLine("Updated the profile picture successfully!");
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update profile picture");
            Console.WriteLine(e.Message);
        }
    }

    //Change user's personal description
    public void UpdateUserDescription(string newDescription)
    {
        try
        {
            _currentMember.UserDescription = newDescription;
            _writer.WriteLine("Description updated successfully! Your new description is: ");
            Console.WriteLine("' " + newDescription + " '");
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update profile picture");
            Console.WriteLine(e.Message);
        }
    }

    public bool VerifyLogin(string username, string password)
    {
        foreach (Member member in _members){
            if (member.Username == username && member.MatchPasswords(password))
            {
                _currentMember = member;
                return true;
            }
        }
        return false;
    }

    public void ViewMyAccountDetails()
    {
        Console.WriteLine(_currentMember);
        ConsoleWriter.ClearWithEnter();
    }
}