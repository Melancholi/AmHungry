using UserNameSpace;
using System.Reflection.Metadata;

public class RecipeController
{

    //fields
    private List<Recipe> recipes;
    private List<Recipe> favoriteRecipes;
    private Recipe currentRecipe;

    //constructor
    public RecipeController()
    {

    }

    //methods

    //create a recipe
    public void CreateRecipe()
    {

    }

    //update recipe's name
    public void UpdateRecipeName(string name)
    {

    }

    //update recipe's description
    public void UpdateRecipeDescription(string description)
    {

    }

    //update recipe's times
    public void UpdateRecipeTimes(double times)
    {

    }

    //update recipe's serving
    public void UpdateRecipeServing(int servings)
    {

    }

    //update recipe's instructions
    public void UpdateRecipeInstructions(string instructions)
    {

    }

    //update recipe's ingredients
    public void UpdateRecipeIngredients()
    {

    }

    //update recipe's tags
    public void UpdateRecipeTags()
    {

    }

    //rate a recipe
    public void RateRecipe(int rate)
    {

    }

    //Returns a list of recipes that contains provided ingredients
    public List<Recipe> SearchByIngredients(List<Ingredients> ingredients)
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
    internal bool RecipesContainsAllIngredients(Recipe recipe, List<Ingredients> ingredients)
    {
        foreach (Ingredients ingredient in ingredients)
        {
            bool ingredientFound = false;
            foreach (Ingredients ingredientRecipe in recipe.Ingredients)
            {
                if (ingredientRecipe.Name.Equals(ingredient.Name))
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
    public List<Recipe> SearchByExactIngredients(List<Ingredients> ingredients)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in recipes)
        {
            //check if the amount of ingredients in the recipe matches the amount of provided ingredients
            if (recipe.Ingredients.Count() == ingredients.Count())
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
            if (recipe.TotalTime <= minutes)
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

    
    //Returns a list of favorite recipes 
    public List<Recipe> SearchByFavoriteList()
    {
        return new List<Recipe>(); //Dummy return
    }

    //Returns a list of recipes based on servings
    //Shall we add a field called Servings in recipe?
    public List<Recipe> SearchByServings()
    {
        return new List<Recipe>(); //Dummy return
    }
}