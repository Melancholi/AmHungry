using UserNameSpace;
public class UserController
{

    //fields
    private List<User> users;
    private User currentUser;
    private ConsoleWriter writer;

    //constructor
    public UserController()
    {

    }

    //Create user and add to the users list
    public void CreateUser()
    {
        

    }

    //Login verification
    public Boolean VerifyLogin()
    {
        return true; //dummy return
    }

    //Change password
    public void UpdatePassword()
    {
        writer.WriteLine("What is the new password for your account?");
        string? newPassword = Console.ReadLine();
        bool samePass = false;
        int attempts = 0;
        while(!samePass){ 
            if(attempts == 3){ //The user has 3 attempts to match the new password they have set. If they are enable to match, they are denied updating it.
                writer.WriteLine("You have reached the limit of attempts. Failed to change password.");
                samePass = true;
            } else{
                 writer.WriteLine("Enter your password once again.");
                string? retypedPassword = Console.ReadLine();
                if(newPassword == retypedPassword){
                    currentUser.Password = newPassword;
                    samePass = true;
                    writer.WriteLine("Password changed successfully! Do NOT share with anyone.");
                } else{
                    writer.WriteLine("The password does not match. Try again.");
                    attempts++;
                }
            }
        }
    }

    //Change profile picture
    public void UpdateProfilePicture()
    {
        writer.WriteLine("What is the new profile picture you wish you change to?");
        string? newProfilePicture = Console.ReadLine();
        currentUser.ProfilePicture = newProfilePicture;
        writer.WriteLine("Updated the profile picture successfully!");
    }
    //Change user's personal description
    public void UpdateUserDescription()
    {
        writer.WriteLine("Enter the new description for your profile.");
        string? newDescription = Console.ReadLine();
        currentUser.UserDescription = newDescription;
        writer.WriteLine("Description updated successfully! Your new description is: ");
        writer.WriteLine("' " + newDescription + " '");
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