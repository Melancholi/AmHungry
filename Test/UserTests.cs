namespace Test;
using UserNameSpace;
[TestClass]
public class UserTests
{

    [TestMethod]
    public void TestGetUsername()
    {
        //Test the getter for username
        User Mark = new("Mark", "test12");
        Assert.AreEqual("Mark", Mark.Username);
    }

    [TestMethod]
    public void TestSetUsername()
    {
        //Test the setter for username
        User Mark = new("Mark", "test12")
        {
            Username = "Daniel"
        };
        Assert.AreEqual("Daniel", Mark.Username);
    }

    [TestMethod]
    public void TestGetUsernameDescription()
    {
        //Test the getter for username description
        User Mark = new("Mark", "test12")
        {
            UserDescription = "Mark is a user that Joined in 2020, he likes mostly caribbean cuisine"
        };
        Assert.AreEqual("Mark is a user that Joined in 2020, he likes mostly caribbean cuisine", Mark.UserDescription);
    }

    [TestMethod]
    public void TestSetUsernameDescription()
    {
        //Test the setter for username description
        User Mark = new("Mark", "test12")
        {
            UserDescription = "Mark is a user that Joined in 2020, he likes mostly caribbean cuisine"
        };
        Mark.UserDescription = "New Description Of Mark";
        Assert.AreEqual("New Description Of Mark", Mark.UserDescription);
    }

    [TestMethod]
    public void TestListFavorite()
    {
        //Test list favorites


    }

    [TestMethod]
    public void TestAddFavRecipe()
    {
        //Test adding favourite recipe
        User Mark = new("Mark", "test12");
        List<string> tags = new List<string> { "desert", "hot" };
        List<Ingredient> ingredients = new List<Ingredient>();
        Ingredient apple = new Ingredient("apple", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        ingredients.Add(apple);
        List<string> instructions = new List<string> { "put in the oven" };

        Recipe applepie = new Recipe("applepie", Mark, "A apple pie", 10, 10, instructions, tags, ingredients, 1);

        Mark.FavoriteRecipes = new List<Recipe> { applepie };

        Assert.AreEqual(applepie, Mark.FavoriteRecipes[0]);
    }

    [TestMethod]
    public void TestDeleteRecipe()
    {
        //Test deleting a recipe
        User Mark = new("Mark", "test12");
        List<string> tags = new List<string> { "desert", "hot" };
        List<Ingredient> ingredients = new List<Ingredient>();
        Ingredient apple = new Ingredient("apple", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");

        ingredients.Add(apple);
        List<string> instructions = new List<string> { "put in the oven" };
        Recipe applepie = new Recipe("applepie", Mark, "A apple pie", 10, 10, instructions, tags, ingredients, 1);

        Mark.FavoriteRecipes = new List<Recipe> { applepie };

        Mark.RemoveFavorite(0);

        Assert.AreEqual(null, Mark.FavoriteRecipes[0]);
    }

    [TestMethod]
    public void TestRemoveFavorite()
    {
        //Test removing favorite recipe
    }

    [TestMethod]
    public void TestUserConstructor()
    {
        //Test the user constructor
    }

}