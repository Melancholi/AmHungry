namespace Test;
using UserNameSpace;
[TestClass]
public class UserControllerTests
{

    [TestMethod]
    public void TestUserControllerConstructor()
    {
        //Test user constructor
        //Arrange
        IConsole mockWrite = new MockWriter();
        List<User> Users = new List<User>();
        Member Danny = new Member("Danny", "Password");
        Users.Add(Danny);
        UserController US = new UserController(mockWrite, Users);
    }

    [TestMethod]
    public void TestCreateUser()
    {
        //Test creating user and located in the users list
        //Arrange
        IConsole mockWrite = new MockWriter();
        List<User> Users = new List<User>();
        User Danny = new Member("Danny", "Password");
        Users.Add(Danny);
        UserController US = new UserController(mockWrite, Users);
        //ASSERT

    }

    [TestMethod]
    public void TestVerifyLogin()
    {
        //Test the login
        //Arrange
        IConsole mockWrite = new MockWriter();
        List<User> Users = new List<User>();
        User Danny = new Member("Danny", "Password");
        Users.Add(Danny);
        //Act
        UserController US = new UserController(mockWrite, Users);
        //Assert
        //small bug this passes even if the password is uppercased
        Assert.AreEqual(true, US.VerifyLogin("Danny", "PassWord"));
    }

    [TestMethod]
    public void TestUpdatePassword()
    {
        //Test the password Change

    }

    [TestMethod]
    public void TestUpdateProfilePicture()
    {
    // Arrange
    IConsole mockWriter = new MockWriter();
    List<User> Users = new List<User>();
    User Danny = new Member("Danny", "Password");
    Users.Add(Danny);

    UserController US = new UserController(mockWriter, Users);

    // Act
    // US.UpdateProfilePicture(); //Gives errors, needs a string parameter.

    // Assert
    // Assert.AreEqual("Removed the description successfully!", ((MockWriter)US.Writer)[1]); // Check the first output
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