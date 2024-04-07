using UserNameSpace;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Linq;
public class RecipeController
{

    //property
    public List<Recipe> Recipes { get; set; }
    public Recipe CurrentRecipe { get; set; }

    //constructor
    public RecipeController(IDataLoader<Recipe> databaseManager)
    {
        Recipes = databaseManager.LoadFromDatabase();
    }

    //methods

    //create a recipe,owner,description,preparationTime,cookingTime,instructions,ratings,tags,ingredients
    public void CreateRecipe(string name, Member owner, string description, double preparationTime, double cookingTime,
                            List<string> instructions, List<string> tags, int servings, List<RecipeIngredient> recipeIngredients)
    {
        foreach (Recipe recipe in Recipes)
        {
            if (recipe.Name.Equals(name))
            {
                throw new ArgumentException("This recipe name already exists in the database!");
            }
        }
        Recipe newRecipe = new Recipe(name, owner, description, preparationTime, cookingTime, instructions, tags, servings, recipeIngredients);
        Recipes.Add(newRecipe);
    }

    //Set currentRecipe before updating the recipe's info
    public void SetCurrentRecipe(Recipe recipe)
    {
        CurrentRecipe = recipe;
    }

    //update currentRecipe's name
    public void UpdateRecipeName(string name)
    {
        try
        {
            CurrentRecipe.Name = name;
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
            CurrentRecipe.Description = description;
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
            CurrentRecipe.PreparationTime = preparationTime;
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
            CurrentRecipe.CookingTime = cookingTime;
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
            CurrentRecipe.Servings = servings;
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
            CurrentRecipe.Instructions = instructions;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's instructions isn't updated because the new instructions doesn't meet the criteria");
        }
    }

    //update recipe's ingredients
    public void UpdateRecipeIngredients(List<RecipeIngredient> recipeIngredients)
    {
        try
        {
            CurrentRecipe.RecipeIngredients = recipeIngredients;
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
            CurrentRecipe.Tags = tags;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The recipe's tags isn't updated because the new tags doesn't meet the criteria");
        }
    }

    // After updating a recipe, the current recipe will then override the one in the list of recipes.
    public void ConfirmUpdate(){
        for(int i = 0; i < Recipes.Count();i++){
            if(Recipes[i] == CurrentRecipe){
                Recipes[i] = CurrentRecipe;
            }
        }
    }

    //Add or Update recipe's rating
    public void RateRecipe(string username, int rating)
    {
        try
        {
            CurrentRecipe.RateRecipe(username, rating);
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The rating is invalid");
        }
    }

    //Returns a list of recipes that contains provided ingredients
    public List<Recipe> SearchByIngredients(List<String> ingredients)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in Recipes)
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
            foreach (RecipeIngredient recipeIngredient in recipe.RecipeIngredients)
            {
                if (recipeIngredient.IngredientProperty.Name.Equals(ingredient, StringComparison.OrdinalIgnoreCase))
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

        foreach (Recipe recipe in Recipes)
        {

            //check if the amount of ingredients in the recipe matches the amount of provided ingredients
            if (recipe.RecipeIngredients.Count() == ingredients.Count())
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

        foreach (Recipe recipe in Recipes)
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

        foreach (Recipe recipe in Recipes)
        {
            if (recipe.Name.Contains(name))
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;
    }

    //Returns recipe based on exact name
    public Recipe SearchByExactName(string name)
    {
        Recipe searchRecipe = null;

        foreach (Recipe recipe in Recipes)
        {
            if (recipe.Name.Equals(name))
            {
                return recipe;
            }
        }
        return searchRecipe;
    }

    //Returns a list of recipes based on description using keyword
    public List<Recipe> SearchByDescription(string keyword)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();

        foreach (Recipe recipe in Recipes)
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

        foreach (Recipe recipe in Recipes)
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

        foreach (Recipe recipe in Recipes)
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

        foreach (Recipe recipe in Recipes)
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

        foreach (Recipe recipe in Recipes)
        {
            if (recipe.Servings >= servings)
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;
    }
    public void DeleteRecipe(Recipe recipe){
        foreach(Recipe curRecipe in Recipes){
            if(curRecipe == recipe){
                Recipes.Remove(recipe);
                break;
            }
        }
    }

    public List<Recipe> SortByCriteria(List<Recipe> recipesList, string criteria)
    {
        switch (criteria.ToLower())
        {
            case "name":
                return recipesList.OrderBy(r => r.Name).ToList();
            case "owner":
                return recipesList.OrderBy(r=>r.Owner.Username).ToList();
            case "time":
                return recipesList.OrderBy(r=>r.TotalTime).ToList();
            case "rating":
                return recipesList.OrderByDescending(r=>r.Ratings).ToList();
            case "serving":
                return recipesList.OrderBy(r=>r.Servings).ToList();
            case "calories":
                return recipesList.OrderByDescending(r=>r.GetTotalCalories()).ToList();
            case "proteins":
                return recipesList.OrderByDescending(r=>r.GetTotalProteins()).ToList();
            case "fats":
                return recipesList.OrderByDescending(r=>r.GetTotalFats()).ToList();
            case "carbs":
                return recipesList.OrderByDescending(r=>r.GetTotalCarbs()).ToList();
            case "cost":
                return recipesList.OrderBy(r=>r.GetTotalCost()).ToList();
            
            default:
                throw new ArgumentException("Invalid criteria");
        }
    }
}