using UserNameSpace;

public class AdminController : UserController{
    private List<Admin> _admins;
    private Admin _currentAdmin;

    public AdminController(List<Admin> admins){
        _admins = admins;
    }

    /// <summary>
    /// Property of the field _admins
    /// </summary>
    public List<Admin> Admins{
        get {return _admins;}
        set {_admins = value;}
    }

    /// <summary>
    /// Property of the field _currentAdmin
    /// </summary>
    public Admin CurrentAdmin{
        get {return _currentAdmin;}
        set {_currentAdmin = value;}
    }

    /// <summary>
    /// This method creates an Admin.
    /// </summary>
    /// <param name="username">The username of the admin in question</param>
    /// <param name="password">The password of the admin in question</param>
    public void CreateAdmin(string username, string password)
    {
        try
        {
            _admins.Add(new Admin(username, password));
            Console.WriteLine("Admin account created successfully!");

        }
        catch (ArgumentException e)
        {
            Console.WriteLine("Unable to create an admin account");
            Console.WriteLine(e.Message);
        }
    }

    /// <summary>
    /// This method deletes this user's account.
    /// </summary>
    public void DeleteMyAccount()
    {
        _admins.Remove(_currentAdmin);
        Console.WriteLine("Deleted your account successfully!"); 
        //makes it so it logs out? or do it in another class
    }

    /// <summary>
    /// This method updates this user password.
    /// </summary>
    /// <param name="newPassword">the new password to update</param>
    public void UpdatePassword(string newPassword)
    {
        try
            {
                _currentAdmin.Password = newPassword;
                Console.WriteLine("Password changed successfully! Do NOT share with anyone.");
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Unable to update password");
                Console.WriteLine(e.Message);
            }
    }

    /// <summary>
    /// This method verifies the login of the admin.
    /// </summary>
    /// <param name="username">The username of an admin that wants to login</param>
    /// <param name="password">The password of an admin that wants to login</param>
    /// <returns></returns>
    public bool VerifyLogin(string username, string password)
    {
        foreach (Admin admin in _admins){
                if (admin.Username == username && admin.MatchPasswords(password))
                {
                    _currentAdmin = admin;
                    return true;
                }
            }
        return false;
    }

    /// <summary>
    /// This method Bans a specified member.
    /// </summary>
    /// <param name="members">The list of members in the DB</param>
    /// <param name="member">the member to be banned</param>
    /// <returns></returns>
    public List<Member> BanMember(List<Member> members, Member member){
        members.Remove(member);
        return members;
    }
}