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

    //Returns a list of recipes based on ingredients
    public List<Recipe> SearchByIngredient()
    {
        return new List<Recipe>(); //Dummy return
    }

    //Returns a list of recipes based on tags
    public List<Recipe> SearchByTag()
    {
        return new List<Recipe>(); //Dummy return
    }

    //Returns a list of recipes based on name
    public List<Recipe> SearchByName()
    {
        return new List<Recipe>(); //Dummy return
    }

    //Returns a list of recipes based on description
    public List<Recipe> SearchByDescription()
    {
        return new List<Recipe>(); //Dummy return
    }

    //Returns a list of recipes based on time
    public List<Recipe> SearchByTime()
    {
        return new List<Recipe>(); //Dummy return
    }

    //Returns a list of recipes based on rating
    public List<Recipe> SearchByRating()
    {
        return new List<Recipe>(); //Dummy return
    }

    //Returns a list of favorite recipes 
    public List<Recipe> SearchByFavoriteList()
    {
        return new List<Recipe>(); //Dummy return
    }

    //Returns a list of recipes based on user
    public List<Recipe> SearchByUser()
    {
        return new List<Recipe>(); //Dummy return
    }

}