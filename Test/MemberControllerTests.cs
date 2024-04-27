// namespace Test;
// using UserNameSpace;
// [TestClass]
// public class UserControllerTests
// {

//     [TestMethod]
//     public void TestUserControllerConstructor()
//     {
//         //Test user constructor
//         //Arrange
//         IConsole mockWrite = new MockWriter();
//         List<Member> members = new List<Member>();
//         Member Danny = new Member("Danny", "Password");
//         members.Add(Danny);
//         MemberController MC = new MemberController( members,mockWrite);
//     }

//     [TestMethod]
//     public void TestCreateUser()
//     {
//         //Test creating user and located in the users list
//         //Arrange
//         IConsole mockWrite = new MockWriter();
//         List<Member> members = new List<Member>();
//         Member Danny = new Member("Danny", "Password");
//         members.Add(Danny);
//         MemberController mc = new MemberController( members,mockWrite);
//         //ACT
//         mc.CreateMember("Danny","Password");
//         //ASSERT
//         Assert.AreEqual("Member account created successfully!",((MockWriter)mc.Writer)[0]);
//     }

//     [TestMethod]
//     public void TestVerifyLogin()
//     {
//         //Test the login
//         //Arrange
//         IConsole mockWrite = new MockWriter();
//         List<Member> members = new List<Member>();
//         Member Danny = new Member("Danny", "Password");
//         members.Add(Danny);
        
//         //Act

//         MemberController mc = new MemberController( members,mockWrite);
//         mc.CurrentMember = Danny;
//         //Assert
//         //small bug this passes even if the password is uppercased 
//         //IT doesnt pass now, which is good I think, so I changed the true to false. - Mint
//         Assert.AreEqual(false, mc.VerifyLogin("Danny", "Passdddword"));
//     }

//     [TestMethod]
//     public void TestVerifyLoginFalse()
//     {
//         //Test the login
//         //Arrange
//         IConsole mockWrite = new MockWriter();
//         List<Member> members = new List<Member>();
//         Member Danny = new Member("Danny", "Password");
//         members.Add(Danny);
//         //Act
//         MemberController mc = new MemberController( members,mockWrite);
//         //Assert
//         //small bug this passes even if the password is uppercased
//         Assert.AreEqual(false, mc.VerifyLogin("Danny", "Passord"));
//     }



//     [TestMethod]
//     public void TestUpdatePassword()
//     {
//         //Test the password Change
//         //Arrange
//         IConsole mockWrite = new MockWriter();
//         List<Member> members = new List<Member>();
//         Member Danny = new Member("Danny", "Password");
//         members.Add(Danny);
//         //Act
//         MemberController mc = new MemberController( members,mockWrite);
//         //Assert
//         mc.CurrentMember = Danny;
//         mc.UpdatePassword("password");
//         //small bug this passes even if the password is uppercased
//         Assert.AreEqual("Password changed successfully! Do NOT share with anyone.",((MockWriter)mc.Writer)[0] );

//     }

//     [TestMethod]
//     public void TestUpdateProfilePicture()
//     {
//     // Arrange
//     IConsole mockWriter = new MockWriter();
//     List<Member> members = new List<Member>();
//     Member Danny = new Member("Danny", "Password");
//     members.Add(Danny);

//     MemberController mc = new MemberController( members,mockWriter);

//     // Act
//     mc.CurrentMember = Danny;
//     mc.UpdateProfilePicture("test");

//     // Assert
//     Assert.AreEqual("Updated the profile picture successfully!", ((MockWriter)mc.Writer)[0]); // Check the first output
// }

//     [TestMethod]
//     public void TestUpdateUserDescription()
//     {
//         //Test the users description being updated
//         //arrange
//         IConsole mockWriter = new MockWriter();
//         List<Member> members = new List<Member>();
//         Member Danny = new Member("Danny", "Password");
//         members.Add(Danny);

//         MemberController mc = new MemberController(members,mockWriter);

//         // Act
//         mc.CurrentMember = Danny;
//         mc.UpdateUserDescription("New description");
        
//         // Assert
//         Assert.AreEqual("Description updated successfully! Your new description is: ", ((MockWriter)mc.Writer)[0]); // Check the first output
//     }

//     [TestMethod]
//     public void TestRemoveProfilePicture()
//     {
//         //Test the user removing their profile picture
//         IConsole mockWriter = new MockWriter();
//         List<Member> members = new List<Member>();
//         Member Danny = new Member("Danny", "Password");
//         members.Add(Danny);

//         MemberController mc = new MemberController(members,mockWriter);

//         // Act
//         mc.CurrentMember = Danny;
//         mc.RemoveProfilePicture();
        
//         // Assert
//         Assert.AreEqual("Removed the profile picture successfully!", ((MockWriter)mc.Writer)[0]); // Check the first output
//     }

//     [TestMethod]
//     public void TestRemoveUserDescription()
//     {
//         //Test the user remvoing their description
//         IConsole mockWriter = new MockWriter();
//         List<Member> members = new List<Member>();
//         Member Danny = new Member("Danny", "Password");
//         members.Add(Danny);

//         MemberController US = new MemberController(members,mockWriter);

//         // Act
//         US.CurrentMember = Danny;
//         US.RemoveMemberDescription();
        
//         // Assert
//         Assert.AreEqual("Removed the description successfully!", ((MockWriter)US.Writer)[0]); // Check the first output
        
//     }

//     [TestMethod]
//     public void TestDeleteAccount()
//     {
//         //Tests user deleting their account
//         IConsole mockWriter = new MockWriter();
//         List<Member> members = new List<Member>();
//         Member Danny = new Member("Danny", "Password");
//         members.Add(Danny);

//         MemberController mc = new MemberController(members,mockWriter);

//         // Act
//         mc.CurrentMember = Danny;
//         mc.DeleteMyAccount();
        
//         // Assert
//         Assert.AreEqual(0, mc.Members.Count); // Check the first output
//     }
// }
