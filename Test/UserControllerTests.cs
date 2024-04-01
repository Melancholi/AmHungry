namespace Test;
using UserNameSpace;
[TestClass]
public class UserControllerTests{
   
    [TestMethod]
    public void TestUserControllerConstructor(){
        //Test user constructor
        //Arrange
        IConsole mockWrite = new MockWriter();
        List<User> Users = new List<User>();
        User Danny = new User("Danny","Password");
        Users.Add(Danny);
        UserController US = new UserController(Users,mockWrite);
        

    }

    [TestMethod]
    public void TestCreateUser(){
        //Test creating user and located in the users list

    }

    [TestMethod]
    public void TestVerifyLogin()
    {
        //Test the login
    }

    [TestMethod]
    public void TestUpdatePassword()
    {
        //Test the password Change
    }

    [TestMethod]
    public void TestUpdateProfilePicture()
    {
        //Test profile picture update
    }

    [TestMethod]
    public void TestUpdateUserDescription()
    {
        //Test the users description being updated
    }

    [TestMethod]
    public void TestRemoveProfilePicture()
    {
        //Test the user removing their profile picture
    }

    [TestMethod]
    public void TestRemoveUserDescription()
    {
        //Test the user remvoing their description
    }

    [TestMethod]
    public void TestDeleteAccount()
    {
        //Tets user deleting their account
    }
}