using System.Runtime.InteropServices;
using UserNameSpace;
public class UserController
{

    //fields
    private List<User> users;
    private User currentUser;
    private ConsoleWriter writer;

    //constructor
    public UserController(IConsole Writer,List<User> Users)
    {
        //Load all the users from the database, must be done later.
        writer = Writer;
        users = Users;
    }

    public User currentUser{
        get { return _currentUser;}
        set { _currentUser = value;}
    }

    //Create user and add to the users list
    public void CreateUser(string username, string password)
    {
        try
        {
            users.Add(new User(username, password));
            writer.WriteLine("Account created successfully!");
        }
        catch (ArgumentException e)
        {
            writer.WriteLine("Unable to create account");
            writer.WriteLine(e.Message);
        }
    }

    //Login verification
    public Boolean VerifyLogin(string username, string password)
    {
        bool isValidLogin = false;
        foreach (User user in users)
        {
            if (user.Username == username || user.Password == password)
            {
                isValidLogin = true;
            }
        }
        return isValidLogin;
        //SetCurrentUser if login is True?
    }

    //Change password
    public void UpdatePassword(string newPassword)
    {
        try
        {
            currentUser.Password = newPassword;
            writer.WriteLine("Password changed successfully! Do NOT share with anyone.");
        }
        catch (ArgumentException e)
        {
            writer.WriteLine("Unable to update password");
            writer.WriteLine(e.Message);
        }
    }

    //Change profile picture
    public void UpdateProfilePicture(string newProfilePicture)
    {
        try
        {
            currentUser.ProfilePicture = newProfilePicture;
            writer.WriteLine("Updated the profile picture successfully!");
        }
        catch (ArgumentException e)
        {
            writer.WriteLine("Unable to update profile picture");
            writer.WriteLine(e.Message);
        }
    }
    //Change user's personal description
    public void UpdateUserDescription(string newDescription)
    {
        try
        {
            currentUser.UserDescription = newDescription;
            writer.WriteLine("Description updated successfully! Your new description is: ");
            writer.WriteLine("' " + newDescription + " '");
        }
        catch (ArgumentException e)
        {
            writer.WriteLine("Unable to update profile picture");
            writer.WriteLine(e.Message);
        }
    }

    //Remove user's profile picture
    public void RemoveProfilePicture()
    {
        currentUser.ProfilePicture = "placeholder, this will be a default pfp."; //change this so it sets a default pfp.
        writer.WriteLine("Removed the profile picture successfully!");
    }

    //Remove user's personal description
    public void RemoveUserDescription()
    {
        currentUser.ProfilePicture = "This user's description is empty. Update it to add information!"; //Change if description is silly.
        writer.WriteLine("Removed the description successfully!");
    }

    //Delete user's account
    public void DeleteAccount()
    {
        users.Remove(currentUser);
        writer.WriteLine("Deleted your account successfully!"); //makes it so it logs out? or do it in another class
    }
}