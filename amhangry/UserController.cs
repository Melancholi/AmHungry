using System.Runtime.InteropServices;
using UserNameSpace;
public interface UserController{
    //Login verification
    public bool VerifyLogin(string username, string password);
    
    //Change password
    public void UpdatePassword(string newPassword);

    //Delete user's account
    public void DeleteMyAccount();

    public void ViewMyAccountDetails();
}