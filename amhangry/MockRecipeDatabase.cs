using UserNameSpace;
//Mock database for recipes:
// Recipe ( name, owner, description, preparationTime, CookingTime, instructions, tags, ingredients, servings) -FORMAT

//Summary of the recipes in the list vvvvvvv

// Recipe("Pancakes", user1, "Delicious pancakes recipe", 10.0, 20.0, instructions1, tags1, new List<Ingredient> { ingredient1 }, 4)));
// Recipe("Salad", user2, "Healthy salad recipe", 5.0, 0.0, instructions2, tags2, new List<Ingredient> { ingredient2 }, 2));
// Recipe("Tomato Salad", user3, "Simple tomato chicken salad recipe", 3.0, 0.0, instructions3, tags3, new List<Ingredient> { ingredient3 }, 2));
// Recipe("Grilled Chicken", user1, "Tasty grilled chicken recipe", 15.0, 30.0, instructions4, tags4, new List<Ingredient> { ingredient4 }, 3));
// Recipe("Rice Bowl", user2, "Quick rice bowl recipe", 10.0, 15.0, instructions5, tags5, new List<Ingredient> { ingredient5 }, 2));
// Recipe("Spinach Saute and Rice", user3, "Simple spinach saute recipe", 5.0, 10.0, instructions6, tags6, new List<Ingredient> { ingredient5, ingredient6, ingredient4 }, 2));
// Recipe("Warm Milk", user1, "Warm milk recipe", 5.0, 0.0, instructions7, tags7, new List<Ingredient> { ingredient7 }, 1));
// Recipe("Cold Milk", user1, "Cold milk recipe", 5.0, 0.0, instructions7, tags7, new List<Ingredient> { ingredient7 }, 1));
public class MockRecipeDatabase : IDataLoader<Recipe>
{
    public List<Recipe> RecipeList { get; set; }

    public List<Recipe> LoadFromDatabase()
    {
        return RecipeList;
    }
    public MockRecipeDatabase()
    {
        RecipeList = new List<Recipe>();
        FillRecipe();
    }
    public void FillRecipe()
    {
        // Create some dummy data for users
        Member user1 = new Member("John", "aaaaaa");
        Member user2 = new Member("Alice", "bbbbbb");
        Member user3 = new Member("Bobby", "cccccc");

        // Create some dummy data for ingredients
        Ingredient ingredient1 = new Ingredient("Flour", "Grains", 5, 2, 0, 20, 200, Unit.Gram);
        Ingredient ingredient2 = new Ingredient("Eggs", "Dairy", 6, 5, 1, 3, 100, Unit.Gram);
        Ingredient ingredient3 = new Ingredient("Tomatoes", "Vegetables", 1, 0, 2, 3, 150, Unit.Gram);
        Ingredient ingredient4 = new Ingredient("Chicken Breast", "Meat", 25, 3, 0, 10, 150, Unit.Gram);
        Ingredient ingredient5 = new Ingredient("Rice", "Grains", 4, 1, 0, 20, 150, Unit.Gram);
        Ingredient ingredient6 = new Ingredient("Spinach", "Vegetables", 2, 0, 1, 2, 100, Unit.Gram);
        Ingredient ingredient7 = new Ingredient("Milk", "Dairy", 3, 2, 4, 5, 200, Unit.Gram);

        // Create some dummy data for RecipeIngredients 
        RecipeIngredient recipeIngredient1 = new RecipeIngredient();
        recipeIngredient1.IngredientProperty = ingredient1;
        recipeIngredient1.Quantity = 200;

        RecipeIngredient recipeIngredient2 = new RecipeIngredient();
        recipeIngredient2.IngredientProperty = ingredient2;
        recipeIngredient2.Quantity = 100;

        RecipeIngredient recipeIngredient3 = new RecipeIngredient();
        recipeIngredient3.IngredientProperty = ingredient3;
        recipeIngredient3.Quantity = 150;

        RecipeIngredient recipeIngredient4 = new RecipeIngredient();
        recipeIngredient4.IngredientProperty = ingredient4;
        recipeIngredient4.Quantity = 150;

        RecipeIngredient recipeIngredient5 = new RecipeIngredient();
        recipeIngredient5.IngredientProperty = ingredient5;
        recipeIngredient5.Quantity = 150;

        RecipeIngredient recipeIngredient6 = new RecipeIngredient();
        recipeIngredient6.IngredientProperty = ingredient6;
        recipeIngredient6.Quantity = 100;

        RecipeIngredient recipeIngredient7 = new RecipeIngredient();
        recipeIngredient7.IngredientProperty = ingredient7;
        recipeIngredient7.Quantity = 200;

        RecipeIngredient recipeIngredient8 = new RecipeIngredient();
        recipeIngredient8.IngredientProperty = ingredient7;
        recipeIngredient8.Quantity = 200;



        // Create some dummy data for instructions
        List<string> instructions1 = new List<string> { "Step 1 flour", "Step 2 grains", "Step 3" };
        List<string> instructions2 = new List<string> { "Step 1 flour", "Step 2 grains" };
        List<string> instructions3 = new List<string> { "Step 1 cut tomatoes", "Step 2 mix with other ingredients" };
        List<string> instructions4 = new List<string> { "Step 1 marinate chicken", "Step 2 grill chicken" };
        List<string> instructions5 = new List<string> { "Step 1 cook rice", "Step 2 serve hot" };
        List<string> instructions6 = new List<string> { "Step 1 wash spinach", "Step 2 cook spinach" };
        List<string> instructions7 = new List<string> { "Step 1 pour milk into a pan", "Step 2 heat until warm" };

        // Create some dummy data for tags
        List<string> tags1 = new List<string> { "Breakfast", "Easy" };
        List<string> tags2 = new List<string> { "Dinner", "Healthy" };
        List<string> tags3 = new List<string> { "Lunch", "Vegetarian" };
        List<string> tags4 = new List<string> { "Dinner", "Protein" };
        List<string> tags5 = new List<string> { "Lunch", "Simple" };
        List<string> tags6 = new List<string> { "Dinner", "Light" };
        List<string> tags7 = new List<string> { "Breakfast", "Warm" };


        // Add more instances of Recipe
        RecipeList.Add(new Recipe("Pancakes", user1, "Delicious pancakes recipe", 10.0, 20.0, instructions1, tags1, 4, new List<RecipeIngredient> { recipeIngredient1 }));
        RecipeList.Add(new Recipe("Salad", user2, "Healthy salad recipe", 5.0, 0.0, instructions2, tags2, 2, new List<RecipeIngredient> { recipeIngredient2 }));
        RecipeList.Add(new Recipe("Tomato Salad", user3, "Simple tomato chicken salad recipe", 3.0, 0.0, instructions3, tags3, 2, new List<RecipeIngredient> { recipeIngredient3 }));
        RecipeList.Add(new Recipe("Grilled Chicken", user1, "Tasty grilled chicken recipe", 15.0, 30.0, instructions4, tags4, 3, new List<RecipeIngredient> { recipeIngredient4 }));
        RecipeList.Add(new Recipe("Rice Bowl", user2, "Quick rice bowl recipe", 10.0, 15.0, instructions5, tags5, 2, new List<RecipeIngredient> { recipeIngredient5 }));
        RecipeList.Add(new Recipe("Spinach Saute and Rice", user3, "Simple spinach saute recipe", 5.0, 10.0, instructions6, tags6, 2, new List<RecipeIngredient> { recipeIngredient4, recipeIngredient5, recipeIngredient6 }));
        RecipeList.Add(new Recipe("Warm Milk", user1, "Warm milk recipe", 5.0, 0.0, instructions7, tags7, 1, new List<RecipeIngredient> { recipeIngredient7 }));
        RecipeList.Add(new Recipe("Cold Milk", user1, "Cold milk recipe", 5.0, 0.0, instructions7, tags7, 1, new List<RecipeIngredient> { recipeIngredient8 }));
    }

    public void SaveToDatabase()
    {

    }


}
