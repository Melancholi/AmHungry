namespace Test;
using UserNameSpace;
[TestClass]
public class RecipeControllerTests{
    
    [TestMethod]
    public void SearchByName_exist()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByName("Rice Bowl");
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }
        expected.Add("Rice Bowl");

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByName_NotExist()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByName("alien");
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByDescription_Exist()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByDescription("salad");
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }
        expected.Add("Salad");
        expected.Add("Tomato Salad");

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByDescription_NotExist()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByDescription("toxic");
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByRating_above1()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByRating(1);
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }

        expected.Add("Pancakes");
        expected.Add("Salad");
        expected.Add("Tomato Salad");
        expected.Add("Grilled Chicken");
        expected.Add("Rice Bowl");
        expected.Add("Spinach Saute and Rice");
        expected.Add("Warm Milk");
        expected.Add("Cold Milk");

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }


    [TestMethod]
    public void SearchByTime_LessOrEqual15mins()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByTime(15);
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }

        expected.Add("Salad");
        expected.Add("Tomato Salad");
        expected.Add("Spinach Saute and Rice");
        expected.Add("Warm Milk");
        expected.Add("Cold Milk");

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByTime_LessOrEquals0()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByTime(0);
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByOwner_OwnerExist()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByUser("Bob");
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }
        expected.Add("Tomato Salad");
        expected.Add("Spinach Saute and Rice");

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByOwner_OwnerNotExist()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByUser("Jamie Oliver");
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByServings_min3()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByServings(3);
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }
        expected.Add("Pancakes");
        expected.Add("Grilled Chicken");

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }


    [TestMethod]
    public void SearchByTags_2Tags()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();
        List<string> tags=new List<string>{"Dinner","Healthy"};

        //Act
        List<Recipe> recipesList = recipeController.SearchByTag(tags);
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }
        expected.Add("Salad");

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByTags_1Tag()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();
        List<string> tags=new List<string>{"Dinner"};

        //Act
        List<Recipe> recipesList = recipeController.SearchByTag(tags);
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }
        expected.Add("Salad");
        expected.Add("Grilled Chicken");
        expected.Add("Spinach Saute and Rice");

        //Assert
         CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByExactIngredients_3ExactIngredients()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByExactIngredients(new List<string>(){"Chicken Breast","Spinach","Rice"});
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }
        expected.Add("Spinach Saute and Rice");

        //Assert
         CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByIngredients_ContainsSpecifiedIngredient()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByIngredients(new List<string>(){"Rice"});
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }
        expected.Add("Rice Bowl");
        expected.Add("Spinach Saute and Rice");

        //Assert
         CollectionAssert.AreEqual(expected, recipeNames);
    }

    //Update
}
