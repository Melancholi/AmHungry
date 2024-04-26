using System.ComponentModel;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using UserNameSpace;
using System.Linq;

public class RecipeController
{
    //property
    public List<Recipe> Recipes { get; set; }
    public Recipe? CurrentRecipe { get; set; }
    private RecipeContext _context;

    //constructor
    public RecipeController(IDataLoader<Recipe> databaseManager)
    {
        Recipes = databaseManager.LoadFromDatabase();
    }

    public RecipeController(RecipeContext recipeContext)
    {
        _context = recipeContext;
        Recipes = new List<Recipe>();
    }

    //methods

    //loads all the recipes to the Recipes field. 
    /*public void LoadAllRecipesFromDB()
    {
        Recipes = _context.Recipes.Include(recipe => recipe.Owner)
            .Include(recipe => recipe.Instructions)
            .Include(recipe => recipe.Tags)
            .Include(recipe => recipe.RecipeIngredients)
            .ThenInclude(ri => ri.Ingredient)
            .Include(recipe => recipe.Rates)
            .ToList<Recipe>();
    }*/

    /// <summary>
    /// Creates a new recipe with the provided details and adds it to the list of recipes.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown if the recipe name already exists in the recipes list.</exception>
    public void CreateRecipe(string name, Member owner, string description, double preparationTime, double cookingTime,
                            List<Instruction> instructions, List<Tag> tags, int servings, List<RecipeIngredient> recipeIngredients)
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

    public void CreateRecipeDB(string name, Member owner, string description, double preparationTime, double cookingTime,
    List<Instruction> instructions, List<Tag> tags, int servings, List<RecipeIngredient> recipeIngredients)
    {
        bool recipeExist = _context.Recipes.Any(recipe => recipe.Name.Equals(name));
        if (recipeExist)
        {
            throw new ArgumentException("This recipe name already exists in the database!");
        }

        List<Tag> dbTags = _context.Tags.ToList<Tag>();

        List<Tag> tagsToAdd = new List<Tag>();

        //Add existing tags from database to the list
        foreach (Tag tag in dbTags)
        {
            bool dbTagExist = tags.Any(t => t.Name.Equals(tag.Name));

            if (dbTagExist)
            {
                tagsToAdd.Add(tag);
            }
        }

        //Add non-existing tags to the list
        foreach (Tag tag in tags)
        {
            bool dbTagExist = dbTags.Any(t => t.Name.Equals(tag.Name));

            if (!dbTagExist && !tagsToAdd.Any(t => t.Name.Equals(tag.Name)))
            {
                tagsToAdd.Add(tag);
            }
        }

        _context.Recipes.Add(new Recipe(name, owner, description, preparationTime, cookingTime, instructions, tagsToAdd, servings, recipeIngredients));
        _context.SaveChanges();
    }

    /// <summary>
    /// Sets the current recipe to the provided recipe.
    /// </summary>
    /// <param name="recipe">The recipe to set as current.</param>
    public void SetCurrentRecipe(Recipe recipe)
    {
        CurrentRecipe = recipe;

    }

    public List<Recipe> getAllRecipesDB(){
        List<Recipe> searchRecipesList = new List<Recipe>();
        searchRecipesList = _context.Recipes
        .Include(r => r.Owner)
        .Include(r => r.Instructions)
        .Include(r => r.Tags)
        .Include(r => r.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(r => r.Rates)
        .ToList();
        return searchRecipesList;
    }


    /// <summary>
    /// Adds or updates the rating for the current recipe.
    /// </summary>
    /// <param name="username">The username of the user providing the rating.</param>
    /// <param name="rating">The rating provided by the user.</param>
    /// <exception cref="ArgumentException">Thrown if the rating is invalid (Invalid int rating, owner rating their own recipe).</exception>
    public void RateRecipe(string username, int rating)
    {
        if (CurrentRecipe != null)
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

    public void RateRecipeDB(string username, int rating)
    {
        if (CurrentRecipe != null)
        {
            try
            {
                CurrentRecipe.RateRecipe(username, rating);
                _context.SaveChanges();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The rating is invalid");
            }
        }
    }

    /// <summary>
    /// Deletes the rating provided by the specified user for the current recipe.
    /// </summary>
    /// <param name="username">The username of the user whose rating is to be deleted.</param>
    public void DeleteRatingRecipe(string username)
    {
        if (CurrentRecipe != null)
        {
            CurrentRecipe.DeleteRating(username);
        }
        else
        {
            Console.WriteLine("Current recipe not selected");
        }
    }

    public void DeleteRatingRecipeDB(string username)
    {
        if (CurrentRecipe != null)
        {
            CurrentRecipe.DeleteRating(username);
            _context.SaveChanges();
        }
        else
        {
            Console.WriteLine("Current recipe not selected");
        }
    }

    /// <summary>
    /// Updates the name of the current recipe.
    /// </summary>
    /// <param name="name">The new name for the recipe.</param>
    /// <exception cref="ArgumentException">Thrown if the new name already exists in the database or if the new name doesn't meet the criteria.</exception>
    public void UpdateRecipeName(string name)
    {
        if (CurrentRecipe != null)
        {
            foreach (Recipe recipe in Recipes)
            {
                if (recipe.Name.Equals(name))
                {
                    throw new ArgumentException("This new recipe name already exists in the database!");
                }
            }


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

    }


    public void UpdateRecipeNameDB(string name)
    {
        if (CurrentRecipe != null)
        {
            bool nameExist = _context.Recipes.Any(recipe => recipe.Name.Equals(name));
            try
            {
                if (nameExist)
                {
                    throw new ArgumentException("This new recipe name already exists in the database ");
                }
                CurrentRecipe.Name = name;
                _context.SaveChanges();
            }

            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The recipe name isn't updated because the new name doesn't meet the criteria");
            }
        }

    }

    /// <summary>
    /// Updates the description of the current recipe.
    /// </summary>
    /// <param name="description">The new description for the recipe.</param>
    /// <exception cref="ArgumentException">Thrown if the new description doesn't meet the criteria.</exception>
    public void UpdateRecipeDescription(string description)
    {
        if (CurrentRecipe != null)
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
    }


    public void UpdateRecipeDescriptionDB(string description)
    {
        if (CurrentRecipe != null)
        {
            try
            {
                CurrentRecipe.Description = description;
                _context.SaveChanges();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The recipe's description isn't updated because the new description doesn't meet the criteria");
            }
        }
    }


    /// <summary>
    /// Updates the preparation time of the current recipe.
    /// </summary>
    /// <param name="preparationTime">The new preparation time for the recipe.</param>
    /// <exception cref="ArgumentException">Thrown if the new preparation time doesn't meet the criteria.</exception>
    public void UpdatePreparationTime(double preparationTime)
    {
        if (CurrentRecipe != null)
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
    }

    public void UpdatePreparationTimeDB(double preparationTime)
    {
        if (CurrentRecipe != null)
        {
            try
            {
                CurrentRecipe.PreparationTime = preparationTime;
                _context.SaveChanges();

            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The recipe's preparation time isn't updated because the new preration time doesn't meet the criteria");
            }
        }
    }

    /// <summary>
    /// Updates the cooking time of the current recipe.
    /// </summary>
    /// <param name="cookingTime">The new cooking time for the recipe.</param>
    /// <exception cref="ArgumentException">Thrown if the new cooking time doesn't meet the criteria.</exception>
    public void UpdateCookingTime(double cookingTime)
    {
        if (CurrentRecipe != null)
        {
            try
            {
                CurrentRecipe.CookingTime = cookingTime;
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The recipe's cooking time isn't updated because the new preration time doesn't meet the criteria");
            }
        }

    }

    public void UpdateCookingTimeDB(double cookingTime)
    {
        if (CurrentRecipe != null)
        {
            try
            {
                CurrentRecipe.CookingTime = cookingTime;
                _context.SaveChanges();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The recipe's cooking time isn't updated because the new preration time doesn't meet the criteria");
            }
        }

    }

    /// <summary>
    /// Updates the instructions of the current recipe.
    /// </summary>
    /// <param name="instructions">The new list of instructions for the recipe.</param>
    /// <exception cref="ArgumentException">Thrown if the new instructions don't meet the criteria.</exception>
    public void UpdateRecipeInstructions(List<Instruction> instructions)
    {
        if (CurrentRecipe != null)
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
    }


    public void UpdateRecipeInstructionsDB(List<Instruction> instructions)
    {
        if (CurrentRecipe != null)
        {
            try
            {
                CurrentRecipe.Instructions = instructions;
                _context.SaveChanges();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The recipe's instructions isn't updated because the new instructions doesn't meet the criteria");
            }
        }
    }

    /// <summary>
    /// Updates the tags of the current recipe.
    /// </summary>
    /// <param name="tags">The new list of tags for the recipe.</param>
    /// <exception cref="ArgumentException">Thrown if the new tags don't meet the criteria.</exception>
    public void UpdateRecipeTags(List<Tag> tags)
    {
        if (CurrentRecipe != null)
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
    }


    public void UpdateRecipeTagsDB(List<Tag> tags)
    {
        if (CurrentRecipe != null)
        {
            List<Tag> dbTags = _context.Tags.ToList<Tag>();

            List<Tag> tagsToAdd = new List<Tag>();

            //Add existing tags from database to the list
            foreach (Tag tag in dbTags)
            {
                bool dbTagExist = tags.Any(t => t.Name.Equals(tag.Name));

                if (dbTagExist)
                {
                    tagsToAdd.Add(tag);
                }
            }

            //Add non-existing tags to the list
            foreach (Tag tag in tags)
            {
                bool dbTagExist = dbTags.Any(t => t.Name.Equals(tag.Name));

                if (!dbTagExist && !tagsToAdd.Any(t => t.Name.Equals(tag.Name)))
                {
                    tagsToAdd.Add(tag);
                }
            }

            try
            {
                CurrentRecipe.Tags = tagsToAdd;
                _context.SaveChanges();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The recipe's tags isn't updated because the new tags doesn't meet the criteria");
            }
        }
    }

    /// <summary>
    /// Updates the servings of the current recipe.
    /// </summary>
    /// <param name="servings">The new number of servings for the recipe.</param>
    /// <exception cref="ArgumentException">Thrown if the new serving size doesn't meet the criteria.</exception>
    public void UpdateRecipeServing(int servings)
    {
        if (CurrentRecipe != null)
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
    }

    public void UpdateRecipeServingDB(int servings)
    {
        if (CurrentRecipe != null)
        {
            try
            {
                CurrentRecipe.Servings = servings;
                _context.SaveChanges();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The recipe's preparation time isn't updated because the new preration time doesn't meet the criteria");
            }
        }
    }

    /// <summary>
    /// Updates the recipe ingredients of the current recipe.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown if the new ingredients don't meet the criteria.</exception>
    public void UpdateRecipeIngredients(List<RecipeIngredient> recipeIngredients)
    {
        if (CurrentRecipe != null)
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
    }

    public void UpdateRecipeIngredientsDB(List<RecipeIngredient> recipeIngredients)
    {
        if (CurrentRecipe != null)
        {
            try
            {
                CurrentRecipe.RecipeIngredients = recipeIngredients;
                _context.SaveChanges();
            }
            catch (ArgumentException e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("The recipe's ingredients isn't updated because the new ingredients doesn't meet the criteria");
            }
        }
    }

    /// <summary>
    /// Confirms the update of the current recipe to the list of recipes
    /// </summary>
    /*public void ConfirmUpdate()
    {
        for (int i = 0; i < Recipes.Count(); i++)
        {
            if (Recipes[i] == CurrentRecipe)
            {
                Recipes[i] = CurrentRecipe;
            }
        }
    }*/

    /// <summary>
    /// Searches for recipes whose name contains the provided keyword.
    /// </summary>
    /// <param name="name">The keyword to search for in the recipe names.</param>
    /// <returns>A list of recipes whose name contains the provided keyword.</returns>
    public List<Recipe> SearchByName(string name)
    {
        List<Recipe> recipesByName = new List<Recipe>();
        recipesByName = _context.Recipes
        .Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates)
        .Where(recipe => recipe.Name.Contains(name)).ToList<Recipe>();
        return recipesByName;
    }

    /// <summary>
    /// Searches for a recipe with the exact specified name.
    /// </summary>
    /// <param name="name">The exact name of the recipe to search for.</param>
    /// <returns>The recipe with the exact specified name, or null if not found.</returns>
    public Recipe? SearchByExactName(string name)
    {

        Recipe? recipeByExactName = null;
        recipeByExactName = _context.Recipes
        .Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates)
        .FirstOrDefault(recipe => recipe.Name.Equals(name));

        return recipeByExactName;
        /*Recipe? searchRecipe = null;

        foreach (Recipe recipe in Recipes)
        {
            if (recipe.Name.Equals(name))
            {
                return recipe;
            }
        }
        return searchRecipe;*/
    }

    /// <summary>
    /// Searches for recipes created by the specified user.
    /// </summary>
    /// <param name="username">The username of the user who created the recipes.</param>
    /// <returns>A list of recipes created by the specified user.</returns>
    public List<Recipe> SearchByUser(string username)
    {
        List<Recipe> searchRecipes = new List<Recipe>();
        searchRecipes = _context.Recipes
        .Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates)
        .Where(recipe => recipe.Owner.Username.Equals(username)).ToList<Recipe>();
        return searchRecipes;
        /*
        foreach (Recipe recipe in Recipes)
        {
            if (recipe.Owner != null && recipe.Owner.Username != null && recipe.Owner.Username.Equals(username))
            {
                searchRecipes.Add(recipe);
            }
        }
        return searchRecipes;*/
    }

    /// <summary>
    /// Searches for recipes that contain the provided keyword in their description.
    /// </summary>
    /// <param name="keyword">The keyword to search for in the recipe descriptions.</param>
    /// <returns>A list of recipes containing the provided keyword in their description.</returns>
    public List<Recipe> SearchByDescription(string keyword)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();
        searchRecipesList = _context.Recipes.Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates).
        Where(recipe => recipe.Description.Contains(keyword)).ToList<Recipe>();
        return searchRecipesList;
        /*
        foreach (Recipe recipe in Recipes)
        {
            if (recipe.Description.Contains(keyword))
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;*/
    }

    /// <summary>
    /// Searches for recipes that take at most the specified number of minutes to prepare and cook.
    /// </summary>
    /// <param name="minutes">The maximum number of minutes for preparation and cooking combined.</param>
    /// <returns>A list of recipes that can be prepared and cooked within the specified time limit.</returns>
    public List<Recipe> SearchByTime(int minutes)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();
        searchRecipesList = _context.Recipes
        .Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates)
        .Where(recipe => recipe.PreparationTime + recipe.CookingTime <= minutes).ToList<Recipe>();
        return searchRecipesList;
        /*
        foreach (Recipe recipe in Recipes)
        {
            if (recipe.TotalTime <= minutes)
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;*/
    }

    /// <summary>
    /// Searches for recipes that contain all of the provided tags.
    /// </summary>
    /// <param name="tags">The list of tags to search for.</param>
    /// <returns>A list of recipes containing all of the provided tags.</returns>
    public List<Recipe> SearchByTag(List<Tag> tags)
    {

        var recipesWithTags = _context.Recipes
        .Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates)
        .ToList();

        var searchRecipesList = recipesWithTags
            .Where(recipe => tags.All(tag => recipe.Tags.Any(recipeTag => recipeTag.Name.Equals(tag.Name, StringComparison.OrdinalIgnoreCase))))
            .ToList();

        return searchRecipesList;
        /*
        foreach (Recipe recipe in Recipes)
        {
            Boolean containsEveryTag = true;

            if (recipe.Tags == null)
            {
                throw new ArgumentNullException("The tags field of the recipe is null!");
            }

            foreach (Tag recipeTag in recipe.Tags)
            {

                bool tagFound = false;

                foreach (Tag tag in tags)
                {
                    if (recipeTag.Name.Equals(tag.Name))
                    {
                        tagFound = true;
                        break;
                    }
                }
                if (!tagFound)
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
        */
    }

    // <summary>
    /// Searches for recipes that serve at least the specified number of servings.
    /// </summary>
    /// <param name="servings">The minimum number of servings.</param>
    /// <returns>A list of recipes that serve at least the specified number of servings.</returns>
    public List<Recipe> SearchByServings(int servings)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();
        searchRecipesList = _context.Recipes
        .Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates)
        .Where(recipe => recipe.Servings >= servings).ToList<Recipe>();
        return searchRecipesList;
        /*
        foreach (Recipe recipe in Recipes)
        {
            if (recipe.Servings >= servings)
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;*/
    }

    /// <summary>
    /// Searches for recipes that contain the provided list of ingredients.
    /// </summary>
    /// <param name="ingredients">The list of ingredients to search for.</param>
    /// <returns>A list of recipes containing the provided ingredients.</returns>
    public List<Recipe> SearchByIngredients(List<string> ingredients)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();
        searchRecipesList = _context.Recipes
        .Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates)
        .ToList<Recipe>();


        List<Recipe> recipesWithIngredients =
        searchRecipesList.Where(recipe => RecipesContainsAllIngredients(recipe, ingredients)).ToList<Recipe>();

        return recipesWithIngredients;
        /*
        foreach (Recipe recipe in Recipes)
        {
            bool containsEverySpecifiedIngredients = RecipesContainsAllIngredients(recipe, ingredients);
            if (containsEverySpecifiedIngredients)
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;*/
    }

    /// <summary>
    /// Searches for recipes that contain ONLY the provided list of ingredients.
    /// </summary>
    /// <param name="ingredients">The list of ingredients to search for.</param>
    /// <returns>A list of recipes containing only the provided ingredients.</returns>
    public List<Recipe> SearchByExactIngredients(List<string> ingredients)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();
        searchRecipesList = _context.Recipes
        .Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates)
        .ToList<Recipe>();

        List<Recipe> recipesWithExactIngredients =
        searchRecipesList.Where(recipe => recipe.RecipeIngredients != null && recipe.RecipeIngredients.Count == ingredients.Count && RecipesContainsAllIngredients(recipe, ingredients)).ToList<Recipe>();

        return recipesWithExactIngredients;
        /*
        foreach (Recipe recipe in Recipes)
        {
            if (recipe.RecipeIngredients == null)
            {
                throw new ArgumentNullException("The recipeIngredients field is null!");
            }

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
        return searchRecipesList;*/
    }

    /// <summary>
    /// Searches for recipes with at least the specified rating.
    /// </summary>
    /// <param name="rating">The minimum rating value to filter the recipes.</param>
    /// <returns>A list of recipes with at least the specified rating.</returns>
    public List<Recipe> SearchByRating(int rating)
    {
        List<Recipe> searchRecipesList = new List<Recipe>();
        searchRecipesList = _context.Recipes
        .Include(recipe => recipe.Owner)
        .Include(recipe => recipe.Instructions)
        .Include(recipe => recipe.Tags)
        .Include(recipe => recipe.RecipeIngredients)
        .ThenInclude(ri => ri.Ingredient)
        .Include(recipe => recipe.Rates)
        .ToList<Recipe>();

        List<Recipe> recipesByRating = searchRecipesList.Where(recipe => recipe.Ratings >= rating).ToList<Recipe>();

        return recipesByRating;
        /*
        foreach (Recipe recipe in Recipes)
        {
            if (recipe.Ratings >= rating)
            {
                searchRecipesList.Add(recipe);
            }
        }
        return searchRecipesList;*/
    }

    /// <summary>
    /// Deletes the specified recipe from the list of recipes.
    /// </summary>
    /// <param name="recipe">The recipe to be deleted.</param>
    public void DeleteRecipe(Recipe recipe)
    {
        foreach (Recipe curRecipe in Recipes)
        {
            if (curRecipe == recipe)
            {
                Recipes.Remove(recipe);
                break;
            }
        }
    }

    public void DeleteRecipeDB(Recipe recipe)
    {
        var existingRecipe = _context.Recipes.FirstOrDefault(r => r.RecipeId == recipe.RecipeId);
        if (existingRecipe != null)
        {
            _context.Recipes.Remove(existingRecipe);
            _context.SaveChanges();
        }
    }

    /// <summary>
    /// Sorts the list of recipes based on the specified criteria.
    /// </summary>
    /// <param name="recipesList">The list of recipes to be sorted.</param>
    /// <param name="criteria">The sorting criteria </param>
    /// <returns>The sorted list of recipes.</returns>
    public List<Recipe> SortByCriteria(List<Recipe> recipesList, string criteria)
    {
        switch (criteria.ToLower())
        {
            case "name":
                return recipesList.OrderBy(r => r.Name).ToList();
            case "owner":
                return recipesList.OrderBy(r => r.Owner.Username).ToList();
            case "time":
                return recipesList.OrderBy(r => r.TotalTime).ToList();
            case "rating":
                return recipesList.OrderByDescending(r => r.Ratings).ToList();
            case "serving":
                return recipesList.OrderBy(r => r.Servings).ToList();
            case "calories":
                return recipesList.OrderByDescending(r => r.GetTotalCalories()).ToList();
            case "proteins":
                return recipesList.OrderByDescending(r => r.GetTotalProteins()).ToList();
            case "fats":
                return recipesList.OrderByDescending(r => r.GetTotalFats()).ToList();
            case "carbs":
                return recipesList.OrderByDescending(r => r.GetTotalCarbs()).ToList();
            case "cost":
                return recipesList.OrderBy(r => r.GetTotalCost()).ToList();

            default:
                throw new ArgumentException("Invalid criteria");
        }
    }

    //Helper method for the method (SearchByIngredients) and (SearchByExactIngredients)
    /// <summary>
    /// Checks if a recipe contains all the provided ingredients.
    /// </summary>
    /// <param name="recipe">The recipe to check.</param>
    /// <param name="ingredients">The list of ingredients to check against.</param>
    /// <returns>True if the recipe contains all provided ingredients, otherwise false.</returns>
    internal bool RecipesContainsAllIngredients(Recipe recipe, List<String> ingredients)
    {
        if (recipe.RecipeIngredients == null)
        {
            throw new ArgumentNullException("The recipe's recipeIngredients field is null!");
        }
        return ingredients.All(ingredient =>
        recipe.RecipeIngredients.Any(recipeIngredient =>
            recipeIngredient.Ingredient != null &&
            recipeIngredient.Ingredient.Name.Equals(ingredient, StringComparison.OrdinalIgnoreCase)));
        /*    
        foreach (string ingredient in ingredients)
        {
            bool ingredientFound = false;
            foreach (RecipeIngredient recipeIngredient in recipe.RecipeIngredients)
            {
                if (recipeIngredient.Ingredient != null && recipeIngredient.Ingredient.Name.Equals(ingredient, StringComparison.OrdinalIgnoreCase))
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
        return true;*/
    }
}
