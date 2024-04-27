
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;

public class IngredientController
{
    private Ingredient? _currentIngredient;

    private List<Ingredient>? _ingredients;

    private RecipeContext _context;

    public List<Ingredient> Ingredients
    {

        get
        {
            if (_ingredients != null)
            {
                return _ingredients;
            }
            else
            {
                throw new Exception("The list of ingredients is null!");
            }
        }
        set
        {
            _ingredients = value;
        }
    }
    public Ingredient CurrentIngredient
    {

        get
        {
            if (_currentIngredient != null)
            {
                return _currentIngredient;
            }
            else
            {
                throw new Exception("The current ingredient is null!");
            }
        }
        set
        {
            _currentIngredient = value;
        }
    }

    public IngredientController(List<Ingredient> ingredients)
    {
        Ingredients = ingredients;
        CurrentIngredient = ingredients[0];
    }

    public IngredientController()
    {

    }

    public IngredientController(RecipeContext recipeContext)
    {
        _context = recipeContext;
    }

    public void CreateIngredient(string name, string category, int protein, int fat,
                                int carbs, double cost, double amount, UnitEntity unit)
    {
        Ingredient newIngredient = new Ingredient(name, category, protein, fat, carbs, cost, amount, unit);
        Ingredients.Add(newIngredient);
    }
    public void SetCurrentIngredient(Ingredient ingredient)
    {
        CurrentIngredient = ingredient;
    }

    //DO WE NEED THIS?
    // public void SetCurrentIngredient(int index)
    // {
    //     if (Ingredients.Count <= index || index < 0)
    //     {
    //         throw new ArgumentException("Invalid index, over or equal to list count or under 0");
    //     }
    //     CurrentIngredient = Ingredients[index];
    // }

    public List<Ingredient> GetAllIngredientsDB()
    {
        List<Ingredient> allIngredients = _context.Ingredients
        .Include(i => i.UnitEntity)
        .ToList();
        return allIngredients;
    }

    public void UpdateIngredientName(string name)
    {
        try
        {
            CurrentIngredient.Name = name;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient name isn't updated because the new name doesn't meet the criteria");
        }
    }

    //====================Database============================
    //UPDATEEE
    public void UpdateIngredientProtein(int protein, Ingredient ingredient)
    {
        try
        {
            ingredient.Protein = protein;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's protein value isn't updated because the new value doesn't meet the criteria.");
        }
    }
    public void UpdateIngredientFat(int fat, Ingredient ingredient)
    {
        try
        {
            ingredient.Fat = fat;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's fat value isn't updated because the new value doesn't meet the criteria.");
        }
    }

    public void UpdateIngredientCarbs(int carbs, Ingredient ingredient)
    {
        try
        {
            ingredient.Carbs = carbs;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's carbs value isn't updated because the new value doesn't meet the criteria.");
        }
    }

    public void UpdateIngredientCost(double cost, Ingredient ingredient)
    {
        try
        {
            ingredient.Cost = cost;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's cost isn't updated because the new cost doesn't meet the criteria.");
        }
    }

    public void UpdateIngredientAmount(double amount, Ingredient ingredient)
    {
        try
        {
            ingredient.Amount = amount;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's amount isn't updated because the new amount doesn't meet the criteria.");
        }
    }

    public void UpdateIngredientCategory(string category, Ingredient ingredient)
    {
        try
        {
            ingredient.Category = category;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient category isn't updated because the new category doesn't meet the criteria");

        }
    }

    public void UpdateCurrentIngredientName(string name, Ingredient ingredient)
    {
        try
        {
            ingredient.Name = name;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient name isn't updated because the new name doesn't meet the criteria");
        }
    }

    public void UpdateIngredientUnit(UnitEntity unit, Ingredient ingredient)
    {
        try
        {
            ingredient.UnitEntity = unit;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's unit isn't updated because the new unit doesn't meet the criteria.");
        }
    }
    //SEARCHHH
    public List<Ingredient> SearchByAmount(double amount)
    {
        var ingredientsList = _context.Ingredients
        .Where(i => i.Amount <= amount)
        .ToList();
        if (ingredientsList == null)
        {
            throw new ArgumentException("No ingredients of that amount");
        }
        return ingredientsList;
    }
    public List<Ingredient> SearchByCost(int cost)
    {
        var ingredientsList = _context.Ingredients
        .Where(i => i.Cost <= cost)
        .ToList();

        if (ingredientsList == null)
        {
            throw new ArgumentException("No ingredients of that unit");
        }
        return ingredientsList;
    }
    public List<Ingredient> SearchByCarbs(int carbs)
    {
        var ingredientsList = _context.Ingredients
        .Where(i => i.Carbs <= carbs)
        .ToList();

        if (ingredientsList == null)
        {
            throw new ArgumentException("No ingredients of that unit");
        }
        return ingredientsList;
    }
    public List<Ingredient> SearchByFat(int fat)
    {
        var ingredientsList = _context.Ingredients
        .Where(i => i.Fat <= fat)
        .ToList();

        if (ingredientsList == null)
        {
            throw new ArgumentException("No ingredients of that unit");
        }
        return ingredientsList;
    }
    public List<Ingredient> SearchByProtein(int protein)
    {
        var ingredientsList = _context.Ingredients
        .Where(i => i.Protein <= protein)
        .ToList();

        if (ingredientsList == null)
        {
            throw new ArgumentException("No ingredients of that unit");
        }
        return ingredientsList;
    }
    public List<Ingredient> SearchByCategory(string category)
    {
        var ingredientsList = _context.Ingredients
        .Where(i => i.Category == category)
        .ToList();

        if (ingredientsList == null)
        {
            throw new ArgumentException("No ingredients of that unit");
        }
        return ingredientsList;
    }

    public List<Ingredient> SearchByUnit(UnitEntity unit)
    {
        var ingredientsList = _context.Ingredients
        .Where(i => i.UnitEntity == unit)
        .ToList();

        if (ingredientsList == null)
        {
            throw new ArgumentException("No ingredients of that unit");
        }
        return ingredientsList;
    }

    public UnitEntity ReturnExistingEntitiyUnit(Unit unit)
    {
        var existingUnit = _context.UnitEntities.Where(u => u.Unit == unit).FirstOrDefault();
        if (existingUnit == null)
        {
            throw new ArgumentException("Unit does not exist");
        }
        return existingUnit;
    }

    //Specific keyword
    public Ingredient SearchByExactName(string name)
    {
        var ingredientsWithExactName = _context.Ingredients
            .Where(w => w.Name.Equals(name))
            .FirstOrDefault();

        if (ingredientsWithExactName == null)
        {
            throw new ArgumentException("Empty search by exactname DB");
        }
        return ingredientsWithExactName;
    }
    //Contains keyword
    public List<Ingredient> SearchByName(string name)
    {
        var ingredientsList = _context.Ingredients
            .Where(i => i.Name.Contains(name))
            .ToList();
        if (ingredientsList == null)
        {
            throw new ArgumentException("No ingredients of that name");
        }
        return ingredientsList;
    }

    public void CreateIngredient(Ingredient ingredient)
    {
        // Query if ingredient already exists 
        var existingIngredient = _context.Ingredients
            .FirstOrDefault(i => i.Name == ingredient.Name);
        Console.WriteLine(existingIngredient);
        if (existingIngredient != null)
        {
            throw new ArgumentException("An ingredient with this name already exists.");
        }

        _context.Ingredients.Add(ingredient);
        _context.SaveChanges();
    }

    public void CreateUnit(UnitEntity unit)
    {

        //query if it exist
        var existingUnit = _context.UnitEntities.FirstOrDefault(u => u.Unit == unit.Unit);

        if (existingUnit != null)
        {
            throw new ArgumentException("Unit already exist");
        }

        _context.UnitEntities.Add(unit);
        _context.SaveChanges();
    }


    //DELETE
    public void DeleteIngredient(Ingredient ingredient)
    {
        // Check if the ingredient already exists in the database
        var existingIngredient = _context.Ingredients
            .FirstOrDefault(i => i.Name == ingredient.Name);

        if (existingIngredient != null)
        {
            _context.Ingredients.Remove(ingredient);
            _context.SaveChanges();

        }
        else
        {
            throw new ArgumentException("An ingredient does not exist.");

        }

    }
}