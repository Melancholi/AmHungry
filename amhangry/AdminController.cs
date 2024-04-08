using UserNameSpace;

public class AdminController : UserController{
    private List<Admin> _admins;
    private Admin _currentAdmin;

    public AdminController(List<Admin> admins){
        _admins = admins;
    }

    public List<Admin> Admins{
        get {return _admins;}
        set {_admins = value;}
    }

    public Admin CurrentAdmin{
        get {return _currentAdmin;}
        set {_currentAdmin = value;}
    }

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

    public void DeleteMyAccount()
    {
        _admins.Remove(_currentAdmin);
        Console.WriteLine("Deleted your account successfully!"); 
        //makes it so it logs out? or do it in another class
    }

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

    public void ViewMyAccountDetails()
    {
        throw new NotImplementedException();
    }

    public List<Member> BanMember(List<Member> members, Member member){
        members.Remove(member);
        return members;
    }
}