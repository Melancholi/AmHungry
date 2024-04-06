namespace Test;
using UserNameSpace;
[TestClass]
public class RecipeControllerTests
{

    [TestMethod]
    public void CreateRecipe_validInputs()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        Member Danny = new Member("danny", "no password");
        List<string> instructions = new List<string> { "put in the oven" };
        List<string> tags = new List<string> { "desert", "hot" };
        List<RecipeIngredient> ingredients = new List<RecipeIngredient>();
        Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);

        RecipeIngredient recipeIngredient1 = new RecipeIngredient();
        recipeIngredient1.IngredientProperty = apple;
        recipeIngredient1.Quantity = 1;

        ingredients.Add(recipeIngredient1);


        //Act
        recipeController.CreateRecipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredients);


        //Assert
        Recipe recipe = recipeController.Recipes[recipeController.Recipes.Count - 1];
        string name = recipe.Name;
        Assert.AreEqual("applepie", name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateRecipe_InvalidInputs()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        Member Danny = new Member("danny", "no password");
        List<string> instructions = new List<string> { "" };
        List<string> tags = new List<string> { "desert", "hot" };
        List<RecipeIngredient> ingredients = new List<RecipeIngredient>();
        Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);

        RecipeIngredient recipeIngredient1 = new RecipeIngredient();
        recipeIngredient1.IngredientProperty = apple;
        recipeIngredient1.Quantity = 1;

        ingredients.Add(recipeIngredient1);

        //Act
        recipeController.CreateRecipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1,ingredients);

    }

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
    public void SearchByRating_above0()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByRating(0);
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
        List<Recipe> recipesList = recipeController.SearchByUser("Bobby");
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
        List<string> tags = new List<string> { "Dinner", "Healthy" };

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
        List<string> tags = new List<string> { "Dinner" };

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
        List<Recipe> recipesList = recipeController.SearchByExactIngredients(new List<string>() { "Chicken Breast", "Spinach", "Rice" });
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
        List<Recipe> recipesList = recipeController.SearchByIngredients(new List<string>() { "Rice" });
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }
        expected.Add("Rice Bowl");
        expected.Add("Spinach Saute and Rice");

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    [TestMethod]
    public void SearchByIngredients_DontContainsIngredientSpecified()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<string> recipeNames = new List<string>();
        List<string> expected = new List<string>();

        //Act
        List<Recipe> recipesList = recipeController.SearchByIngredients(new List<string>() { "human" });
        foreach (Recipe recipe in recipesList)
        {
            recipeNames.Add(recipe.Name);
        }

        //Assert
        CollectionAssert.AreEqual(expected, recipeNames);
    }

    //Update section

    [TestMethod]
    public void UpdateRecipeName_validNewName()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdateRecipeName("RecipeNewName");

        //Assert
        Assert.AreEqual("RecipeNewName", recipeController.CurrentRecipe.Name);
    }

    [TestMethod]
    public void UpdateRecipeName_NoChangeDueInvalidNewName()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s name is Pancakes
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        //no change to the name due invalid new name (less than 4 characters)
        recipeController.UpdateRecipeName("abc");

        //Assert
        Assert.AreEqual("Pancakes", recipeController.CurrentRecipe.Name);
    }

    [TestMethod]
    public void UpdateRecipeName_EmptyNewName()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s name is Pancakes
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        //no change to the name due invalid new name 
        recipeController.UpdateRecipeName("");

        //Assert
        Assert.AreEqual("Pancakes", recipeController.CurrentRecipe.Name);
    }

    [TestMethod]
    public void UpdateRecipeDescription_ValidNewDescription()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s name is Pancakes
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdateRecipeDescription("Best fast pancake recipe");

        //Assert
        Assert.AreEqual("Best fast pancake recipe", recipeController.CurrentRecipe.Description);
    }

    [TestMethod]
    public void UpdateRecipeDescription_NoChangeDueInvalidDescription()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s description is Delicious pancakes recipe
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdateRecipeDescription("abc"); //no change due invalid description

        //Assert
        Assert.AreEqual("Delicious pancakes recipe", recipeController.CurrentRecipe.Description);
    }

    [TestMethod]
    public void UpdateRecipeDescription_EmptyNewDescription()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s description is Delicious pancakes recipe
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdateRecipeDescription(""); //no change due invalid description

        //Assert
        Assert.AreEqual("Delicious pancakes recipe", recipeController.CurrentRecipe.Description);
    }

    [TestMethod]
    public void UpdatePreparationTime_ValidNewPreparationTime()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s preparation time is 10.0
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdatePreparationTime(15);

        //Assert
        Assert.AreEqual(15.0, recipeController.CurrentRecipe.PreparationTime);
    }

    [TestMethod]
    public void UpdatePreparationTime_NoChangeDueInvalidNewPreparationTime()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s preparation time is 10.0
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdatePreparationTime(-44);

        //Assert
        Assert.AreEqual(10.0, recipeController.CurrentRecipe.PreparationTime);
    }


    [TestMethod]
    public void UpdateCookingTime_validNewCookingTime()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s preparation time is 20.0
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdateCookingTime(30);

        //Assert
        Assert.AreEqual(30.0, recipeController.CurrentRecipe.CookingTime);
    }

    [TestMethod]
    public void UpdateCookingTime_NoChangeDueInvalidNewCookingTime()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s cooking time is 20.0
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdateCookingTime(-5);

        //Assert
        Assert.AreEqual(20.0, recipeController.CurrentRecipe.CookingTime);
    }


    [TestMethod]
    public void UpdateRecipeServing_ValidNewServings()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s servings is 4
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdateRecipeServing(5);

        //Assert
        Assert.AreEqual(5, recipeController.CurrentRecipe.Servings);
    }

    [TestMethod]
    public void UpdateRecipeServing_NoChangeDueInvalidNewServings()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s servings is 4
        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.UpdateRecipeServing(0);

        //Assert
        Assert.AreEqual(4, recipeController.CurrentRecipe.Servings);
    }


    [TestMethod]
    public void UpdateRecipeInstructions_ValidNewInstructions()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s instructions is Step 1 floor, Step 2 grains, Step 3
        recipeController.SetCurrentRecipe(recipes[0]);
        List<string> newInstructions = new List<string> { "Step 1 add flour", "Step 2 add grains", "Step 3 mix together" };

        //Act
        recipeController.UpdateRecipeInstructions(newInstructions);

        //Assert
        CollectionAssert.AreEqual(newInstructions, recipeController.CurrentRecipe.Instructions);
    }

    [TestMethod]
    public void UpdateRecipeInstructions_NoChangeDueValidNewInstructions()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s instructions is Step 1 floor, Step 2 grains, Step 3
        recipeController.SetCurrentRecipe(recipes[0]);
        List<string> newInstructions = new List<string> { "a", "", "" };

        //Act
        recipeController.UpdateRecipeInstructions(newInstructions);
        List<string> expected = new List<string> { "Step 1 flour", "Step 2 grains", "Step 3" };

        //Assert
        CollectionAssert.AreEqual(expected, recipeController.CurrentRecipe.Instructions);
    }


    [TestMethod]
    public void UpdateRecipeIngredients_ValidNewIngredients()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s ingredients are Flour and Eggs
        recipeController.SetCurrentRecipe(recipes[0]);
        Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
        Ingredient orange = new Ingredient("orange", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
        List<RecipeIngredient> ingredients = new List<RecipeIngredient>();
        
        RecipeIngredient ingredient1 = new RecipeIngredient();
        ingredient1.IngredientProperty=banana;
        ingredient1.Quantity=1;

        RecipeIngredient ingredient2 = new RecipeIngredient();
        ingredient2.IngredientProperty=orange;
        ingredient2.Quantity=2;

        ingredients.Add(ingredient1);
        ingredients.Add(ingredient2);


        //Act
        recipeController.UpdateRecipeIngredients(ingredients);
        //Assert
        CollectionAssert.AreEqual(ingredients, recipeController.CurrentRecipe.RecipeIngredients);
    }

    [TestMethod]
    public void UpdateRecipeIngredients_NoChangeDueInvalidNewIngredients()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s ingredients are Flour and Eggs
        recipeController.SetCurrentRecipe(recipes[0]);

        List<RecipeIngredient> originalIngredients = recipeController.CurrentRecipe.RecipeIngredients;
        List<RecipeIngredient> newIngredients = new List<RecipeIngredient>();
        newIngredients.Add(null);

        //Act
        recipeController.UpdateRecipeIngredients(newIngredients);
        //Assert
        CollectionAssert.AreEqual(originalIngredients, recipeController.CurrentRecipe.RecipeIngredients);
    }

    [TestMethod]
    public void UpdateRecipeTags_ValidNewTags()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s tags are Breakfast and Easy
        recipeController.SetCurrentRecipe(recipes[0]);

        List<string> newTags = new List<string> { "Pancake", "Fast" };

        //Act
        recipeController.UpdateRecipeTags(newTags);
        //Assert
        CollectionAssert.AreEqual(newTags, recipeController.CurrentRecipe.Tags);
    }

    [TestMethod]
    public void UpdateRecipeTags_NoChangeDueInvalidNewTags()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;
        //recipes[0]'s tags are Breakfast and Easy
        recipeController.SetCurrentRecipe(recipes[0]);

        List<string> newTags = new List<string> { "", "a" };

        //Act
        recipeController.UpdateRecipeTags(newTags);
        List<string> expected = new List<string> { "Breakfast", "Easy" };

        //Assert
        CollectionAssert.AreEqual(expected, recipeController.CurrentRecipe.Tags);
    }

    [TestMethod]
    public void RateRecipe_Add1Rating()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;

        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.RateRecipe("Tommy", 5);

        //Assert
        Assert.AreEqual(5, recipeController.CurrentRecipe.Ratings);
    }

    [TestMethod]
    public void RateRecipe_Add2Rating()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;

        recipeController.SetCurrentRecipe(recipes[0]);

        //Act
        recipeController.RateRecipe("Tommy", 5);
        recipeController.RateRecipe("Thiha", 4);

        //Assert
        Assert.AreEqual(4.5, recipeController.CurrentRecipe.Ratings);
    }

    [TestMethod]
    public void RateRecipe_AddNegativeRating()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;

        recipeController.SetCurrentRecipe(recipes[0]);
        recipeController.RateRecipe("Tommy", 5);
        //Act

        recipeController.RateRecipe("Thiha", -5555);

        //Assert
        Assert.AreEqual(5, recipeController.CurrentRecipe.Ratings);
    }

    [TestMethod]
    public void RateRecipe_UpdateUserRating()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;

        recipeController.SetCurrentRecipe(recipes[0]);
        recipeController.RateRecipe("Tommy", 5);
        recipeController.RateRecipe("Thiha", 4);
        //Act

        recipeController.RateRecipe("Tommy", 4);

        //Assert
        Assert.AreEqual(4, recipeController.CurrentRecipe.Ratings);
    }

    [TestMethod]
    public void RateRecipe_OwnerRatingOwnRecipe()
    {
        //Arrange
        MockRecipeDatabase database = new MockRecipeDatabase();
        RecipeController recipeController = new RecipeController(database);
        List<Recipe> recipes = recipeController.Recipes;

        recipeController.SetCurrentRecipe(recipes[0]); //John is owner of recipes[0]
        recipeController.RateRecipe("Tommy", 5);
        //Act

        recipeController.RateRecipe("John", 4);

        //Assert
        Assert.AreEqual(5, recipeController.CurrentRecipe.Ratings);
    }


}
