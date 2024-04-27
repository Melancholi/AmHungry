using System.Numerics;
using Microsoft.EntityFrameworkCore;
using UserNameSpace;

namespace Test;

[TestClass]
public class MemberControllerDBTests
{

    //HELPER METHODS

    /// <summary>
    /// Does the setup process of the mockSet based off the QueriedList given
    /// </summary>
    /// <returns>
    /// returns the setup mockSet
    /// </returns>
    private Mock<DbSet<Member>> setUpMockSet(IQueryable<Member> dataSet)
    {
        var mockSet = new Mock<DbSet<Member>>();
        mockSet.As<IQueryable<Member>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Member>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Member>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Member>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());
        return mockSet;
    }
    private Mock<RecipeContext> setUpMockContext(Mock<DbSet<Member>> mockSet)
    {
        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(c => c.Members).Returns(mockSet.Object);
        return mockContext;
    }

    //TESTS
    [TestMethod]
    public void TestCreatingMember_AddedToDb_Once_Success()
    {
        //Arrange
        var members = new List<Member>();
        var mockSet = setUpMockSet(members.AsQueryable());
        var mockContext = setUpMockContext(mockSet);
        var mc = new MemberController(mockContext.Object);
        //Act
        mc.CreateMemberDB("Danny", "123456");
        //Assert
        mockSet.Verify(m => m.Add(It.IsAny<Member>()), Times.Once());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TestCreatingMember_ThrowsException_WhenUsernameExists()
    {
        //Arrange
        var existingMembers = new Member("Danny", "123456");
        var dataSet = new List<Member> { existingMembers }.AsQueryable();
        var mockSet = setUpMockSet(dataSet);
        var mockContext = setUpMockContext(mockSet);
        var mockService = new MemberController(mockContext.Object);
        //Act
        mockService.CreateMemberDB("Danny", "123456");
    }

    [TestMethod]
    public void TestVerifyLogin_ReturnsTrue_WhenUsernameAndPasswordMatch()
    {
        //Arrange
        var existingMembers = new Member("Danny", "123456");
        var dataSet = new List<Member> { existingMembers }.AsQueryable();
        var mockSet = setUpMockSet(dataSet);
        var mockContext = setUpMockContext(mockSet);
        var mockService = new MemberController(mockContext.Object);
        //Act
        var result = mockService.VerifyLoginDB("Danny", "123456");
        //Assert
        Assert.IsTrue(result);
    }
    
    [TestMethod]
    public void TestAddFavoriteRecipe_AddsRecipeToMember_Once()
    {
        //Arrange
        var existingMembers = new Member("Danny", "123456");
        var dataSet = new List<Member> { existingMembers }.AsQueryable();
        var mockSet = setUpMockSet(dataSet);
        var mockContext = setUpMockContext(mockSet);
        var mockService = new MemberController(mockContext.Object);
        mockService.CurrentMember = mockService.GetMember("Danny");
        Ingredient ingredient = new Ingredient("Apple", "fruit", 10, 10, 10, 1, 1, new UnitEntity(Unit.Gram));
        List<Ingredient> ingredients = new List<Ingredient>();
        ingredients.Add(ingredient);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Quantity = 10;
        recipeIngredient.Ingredient = ingredient;
        List<RecipeIngredient> recipeIngredients = new List<RecipeIngredient>();
        recipeIngredients.Add(recipeIngredient);
        Tag tag = new Tag("Fruity");
        List<Tag> tags = new List<Tag>();
        tags.Add(tag);
        List<Instruction> instructions = new List<Instruction>();
        instructions.Add(new Instruction("Step 1: Cut the apples"));
        var recipe = new Recipe("ApplePie", existingMembers, "A hot apple pie", 20, 20, instructions, tags, 5, recipeIngredients);
        //Act
        mockService.AddFavRecipeDb(recipe);
        //Assert
        mockSet.Verify(m => m.Update(It.IsAny<Member>()), Times.Once());
    }
    
}