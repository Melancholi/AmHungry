using UserNameSpace;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

public class RecipeController
{

    //fields
    private List<Recipe> recipes;
    private List<Recipe> favoriteRecipes; // to be moved to user class (?)
    private Recipe currentRecipe;

    //constructor
    public RecipeController(IDataLoader<Recipe> databaseManager)
    {
        recipes = databaseManager.LoadFromDatabase();
    }


    //methods

    //create a recipe,owner,description,preparationTime,cookingTime,instructions,ratings,tags,ingredients
    public void CreateRecipe(string name, User owner, string description, double preparationTime, double cookingTime,
                            List<string> instructions, int ratings, List<string> tags, List<Ingredient> ingredients, int servings)
    {
        Recipe newRecipe = new Recipe(name, owner, description, preparationTime, cookingTime, instructions, tags, ingredients, servings);
        recipes.Add(newRecipe);
    }

    //update currentRecipe's name
    public void UpdateRecipeName(string name)
    {
        try
        {
            currentRecipe.Name = name;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe name isn't updated because the new name doesn't meet the criteria");
        }
    }

    //update currentRecipe's description
    public void UpdateRecipeDescription(string description)
    {
        try
        {
            currentRecipe.Description = description;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's description isn't updated because the new description doesn't meet the criteria");
        }
    }

    //update currentRecipe's preparationTime
    public void UpdatePreparationTime(double preparationTime)
    {
        try
        {
            currentRecipe.PreparationTime = preparationTime;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's preparation time isn't updated because the new preration time doesn't meet the criteria");
        }
    }

    //update currentRecipe's cookingTime
    public void UpdateCookingTime(double cookingTime)
    {
        try
        {
            currentRecipe.CookingTime = cookingTime;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's preparation time isn't updated because the new preration time doesn't meet the criteria");
        }
    }

    //update currentRecipe's serving
    public void UpdateRecipeServing(int servings)
    {
        try
        {
            currentRecipe.Servings = servings;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's preparation time isn't updated because the new preration time doesn't meet the criteria");
        }
    }

    //update recipe's instructions
    public void UpdateRecipeInstructions(List<string> instructions)
    {
        try
        {
            currentRecipe.Instructions = instructions;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's instructions isn't updated because the new instructions doesn't meet the criteria");
        }
    }

    //update recipe's ingredients
    public void UpdateRecipeIngredients(List<Ingredient> ingredients)
    {
        try
        {
            currentRecipe.IngredientsList = ingredients;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's ingredients isn't updated because the new ingredients doesn't meet the criteria");
        }
    }

    //update recipe's tags
    public void UpdateRecipeTags(List<string> tags)
    {
        try
        {
            currentRecipe.Tags = tags;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's tags isn't updated because the new tags doesn't meet the criteria");
        }
    }

    //update recipe's rating
    public void UpdateRecipeRating(int rating)
    {
        try
        {
            currentRecipe.Ratings = rating;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's rating isn't updated because the new rating doesn't meet the criteria");
        }
    }

    //rate a recipe
    public void RateRecipe(int rate)
    {

    }

    //Returns a list of recipes that contains provided ingredients
    public List<Recipe> SearchByIngredients(List<String> ingredients)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            bool containsEveryIngredients = RecipesContainsAllIngredients(recipe, ingredients);
            if (containsEveryIngredients)
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;
    }

    //Helper method for the method above (SearchByIngredients) and below (SearchByExactIngredients)
    // It checks if the provided ingredients are all in the recipe's ingredients
    internal bool RecipesContainsAllIngredients(Recipe recipe, List<String> ingredients)
    {
        foreach (string ingredient in ingredients)
        {
            bool ingredientFound = false;
            foreach (Ingredient ingredientRecipe in recipe.IngredientsList)
            {
                if (ingredientRecipe.Name.Equals(ingredient, StringComparison.OrdinalIgnoreCase))
                {
                    ingredientFound = true;
                    break;
                }
            }
            if (!ingredientFound)
            {
                return false;
            }
        }
        return true;
    }


    //Returns a list of recipes that contains ONLY provided ingredients
    public List<Recipe> SearchByExactIngredients(List<string> ingredients)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            //check if the amount of ingredients in the recipe matches the amount of provided ingredients
            if (recipe.IngredientsList.Count() == ingredients.Count())
            {
                bool containsExactIngredients = RecipesContainsAllIngredients(recipe, ingredients);
                if (containsExactIngredients)
                {
                    searchRecipesList.Add(recipe);
                }
            }
        }
        return searchRecipesList;
    }


    //Returns a list of recipes based on tags
    public List<Recipe> SearchByTag(List<string> tags)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            bool containsEveryTag = true;
            foreach (string tag in tags)
            {

                if (!recipe.Tags.Contains(tag))
                {
                    containsEveryTag = false;
                    break;
                }
            }
            if (containsEveryTag)
            {
                searchRecipesList.Add(recipe);
            }
        }

        return searchRecipesList;
    }

    //Returns a list of recipes based on name
    public List<Recipe> SearchByName(string name)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            if (recipe.Name.Contains(name))
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;
    }

    //Returns a list of recipes based on description using keyword
    public List<Recipe> SearchByDescription(string keyword)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            if (recipe.Description.Contains(keyword))
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;
    }

    //Returns a list of recipes based on time (at most)
    public List<Recipe> SearchByTime(int minutes)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            if (recipe.TotalTime() <= minutes)
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;
    }

    //Returns a list of recipes based on rating (at least)
    public List<Recipe> SearchByRating(int rating)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            if (recipe.Ratings >= rating)
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;
    }

    //Returns a list of recipes based on user
    public List<Recipe> SearchByUser(string username)
    {
        List<Recipe> searchRecipes = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            if (recipe.Owner.Username.Equals(username))
            {
                searchRecipes.Add(recipe);
            }
        }
        return searchRecipes;
    }

    //Returns a list of recipes based on servings
    public List<Recipe> SearchByServings(int servings)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            if (recipe.Servings >= servings)
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;
    }

    //Returns a list of favorite recipes. Might be moved to User class
    /*public List<Recipe> SearchByFavoriteList()
    {
        return new List<Recipe>(); //Dummy return
    }*/
}