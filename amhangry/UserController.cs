using System.Runtime.InteropServices;
using UserNameSpace;
public class UserController
{

    //fields
    private List<User> _users;
    private User _currentUser;
    private IConsole _writer;

    //constructor
    public UserController(IConsole Writer, List<User> users)
    {
        //Load all the users from the database, must be done later.
        _writer = Writer;
        _users = users;
    }

    public List<User> Users
    {
        get { return _users; }
        set { _users = value; }
    }

    public User CurrentUser
    {
        get { return _currentUser; }
        set { _currentUser = value; }
    }

    public IConsole Writer
    {
        get { return _writer; }
        set { _writer = value; }
    }

    public void SetCurrentUser(string username)
    {
        foreach (User user in _users)
        {
            if (user.Username == username)
            {
                _currentUser = user;
            }
        }
    }

    //Create user and add to the _users list
    public void CreateUser(string username, string password)
    {

        try
        {
            _users.Add(new Member(username, password));
            _writer.WriteLine("Account created successfully!");
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to create account");
            _writer.WriteLine(e.Message);
        }
    }

    //Login verification
    public bool VerifyLogin(string username, string password)
    {
        foreach (User user in _users)
        {
            if (user.Username == username && user.MatchPasswords(password))
            {
                _currentUser = user;
                return true;
            }
        }
        return false;
    }
    //SetCurrentUser if login is True?


    //Change password
    public void UpdatePassword(string newPassword)
    {
        try
        {
            _currentUser.Password = newPassword;
            _writer.WriteLine("Password changed successfully! Do NOT share with anyone.");
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update password");
            _writer.WriteLine(e.Message);
        }
    }

    //Change profile picture
    public void UpdateProfilePicture(string newProfilePicture)
    {
        try
        {
            if(_currentUser is Member){
                Member member = (Member)_currentUser;
                member.ProfilePicture = newProfilePicture;
                _writer.WriteLine("Updated the profile picture successfully!");
                _currentUser = member;
            }  else{
                Console.WriteLine("You tried to update the profile picture of an account that isn't a member.");
            }
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update profile picture");
            _writer.WriteLine(e.Message);
        }
    }
    //Change user's personal description
    public void UpdateUserDescription(string newDescription)
    {
        try
        {
            if(_currentUser is Member){
                Member member = (Member)_currentUser;
                member.UserDescription = newDescription;
                _currentUser = member;
                _writer.WriteLine("Description updated successfully! Your new description is: ");
                _writer.WriteLine("' " + newDescription + " '");
            } else{
                Console.WriteLine("You tried to view the description of an account that isn't a member.");
            }
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update profile picture");
            _writer.WriteLine(e.Message);
        }
    }

    //Remove user's profile picture
    public void RemoveProfilePicture()
    {
        if(_currentUser is Member){
            Member member = (Member)_currentUser;
            member.ProfilePicture = "placeholder, this will be a default pfp."; //change this so it sets a default pfp.
            _writer.WriteLine("Removed the profile picture successfully!");
            _currentUser = member;
        }
    }

    //Remove user's personal description
    public void RemoveUserDescription()
    {
        Member member = (Member)_currentUser;
        member.ProfilePicture = "This user's description is empty. Update it to add information!"; //Change if description is silly.
        _writer.WriteLine("Removed the description successfully!");
        _currentUser = member;
    }

    //Delete user's account
    public void DeleteAccount()
    {
        _users.Remove(_currentUser);
        _writer.WriteLine("Deleted your account successfully!"); //makes it so it logs out? or do it in another class
    }

    public void ViewMyAccountDetails(){
        Console.WriteLine(_currentUser);
        ConsoleWriter.ClearWithEnter();
    }

    public void ListFavoriteRecipes(){
        Member member = (Member)_currentUser;
        member.ListFavorite();
    }

    public void ListOwnedRecipes(){
        if(_currentUser is Member){
            Member member = (Member)_currentUser;
            member.ListOwnedRecipe();
        } else{
            Console.WriteLine("This user is not able to view their owned recipes list.");
        }
    }

    public void AddFavRecipe(Recipe recipe){
        Member member = (Member)_currentUser;
        if (member.FavoriteRecipes != null){
            foreach (Recipe favRecipe in member.FavoriteRecipes)
            {
                if (favRecipe.Equals(recipe))
                {
                    throw new ArgumentException("Recipe already exists in favorite list");
                }
            }
        }
        member.FavoriteRecipes.Add(recipe);
        _currentUser = member;
    }

    public void DeleteAFavRecipe(Recipe recipe){
        Member member = (Member)_currentUser;
        if (member.FavoriteRecipes != null){
            foreach (Recipe favRecipe in member.FavoriteRecipes)
            {
                if (favRecipe.Equals(recipe))
                {
                    throw new ArgumentException("Recipe already exists in favorite list");
                }
            }
        }
        member.FavoriteRecipes.Remove(recipe);
        _currentUser = member;
    }
}