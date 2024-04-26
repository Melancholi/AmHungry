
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

    public IngredientController(){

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

    public List<Ingredient> GetAllIngredientsDB(){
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

    public void UpdateIngredientCategory(string category)
    {
        try
        {
            CurrentIngredient.Category = category;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient category isn't updated because the new category doesn't meet the criteria");
        }
    }

    public void UpdateIngredientProtein(int protein)
    {
        try
        {
            CurrentIngredient.Protein = protein;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's protein value isn't updated because the new value doesn't meet the criteria.");
        }
    }
    public void UpdateIngredientFat(int fat)
    {
        try
        {
            CurrentIngredient.Fat = fat;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's fat value isn't updated because the new value doesn't meet the criteria.");
        }
    }
    public void UpdateIngredientCarbs(int carbs)
    {
        try
        {
            CurrentIngredient.Carbs = carbs;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's carbs value isn't updated because the new value doesn't meet the criteria.");
        }
    }
    public void UpdateIngredientCost(double cost)
    {
        try
        {
            CurrentIngredient.Cost = cost;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's cost isn't updated because the new cost doesn't meet the criteria.");
        }
    }
    public void UpdateIngredientAmount(double amount)
    {
        try
        {
            CurrentIngredient.Amount = amount;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's amount isn't updated because the new amount doesn't meet the criteria.");
        }
    }

    public void UpdateIngredientUnit(UnitEntity unit)
    {
        try
        {
            CurrentIngredient.UnitEntity = unit;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's unit isn't updated because the new unit doesn't meet the criteria.");
        }
    }

    public List<Ingredient> SearchByName(string name)
    {

        List<Ingredient> searchIngredientsList = new List<Ingredient>();

        foreach (Ingredient ingredient in Ingredients)
        {
            if (ingredient.Name.Contains(name))
            {
                searchIngredientsList.Add(ingredient);
            }
        }
        return searchIngredientsList;
    }

    public List<Ingredient> SearchByExactName(string name) //If ingredient name is unique, should it return the ingredient instead of list?
    {
        List<Ingredient> searchIngredientsList = new List<Ingredient>();

        foreach (Ingredient ingredient in Ingredients)
        {
            if (ingredient.Name.Equals(name))
            {
                searchIngredientsList.Add(ingredient);
            }
        }
        return searchIngredientsList;
    }


    public List<Ingredient> SearchByCategory(string category)
    {
        List<Ingredient> searchIngredientsList = new List<Ingredient>();

        foreach (Ingredient ingredient in Ingredients)
        {
            if (ingredient.Category.Equals(category))
            {
                searchIngredientsList.Add(ingredient);
            }
        }
        return searchIngredientsList;
    }
    public List<Ingredient> SearchByProtein(int protein)
    {
        List<Ingredient> searchIngredientsList = new List<Ingredient>();

        foreach (Ingredient ingredient in Ingredients)
        {
            if (ingredient.Protein <= protein)
            {
                searchIngredientsList.Add(ingredient);
            }
        }
        return searchIngredientsList;
    }
    public List<Ingredient> SearchByFat(int fat)
    {
        List<Ingredient> searchIngredientsList = new List<Ingredient>();

        foreach (Ingredient ingredient in Ingredients)
        {
            if (ingredient.Fat <= fat)
            {
                searchIngredientsList.Add(ingredient);
            }
        }
        return searchIngredientsList;
    }
    public List<Ingredient> SearchByCarbs(int carbs)
    {
        List<Ingredient> searchIngredientsList = new List<Ingredient>();

        foreach (Ingredient ingredient in Ingredients)
        {
            if (ingredient.Carbs <= carbs)
            {
                searchIngredientsList.Add(ingredient);
            }
        }
        return searchIngredientsList;
    }
    public List<Ingredient> SearchByCost(int cost)
    {
        List<Ingredient> searchIngredientsList = new List<Ingredient>();

        foreach (Ingredient ingredient in Ingredients)
        {
            if (ingredient.Cost <= cost)
            {
                searchIngredientsList.Add(ingredient);
            }
        }
        return searchIngredientsList;
    }
    public List<Ingredient> SearchByAmount(double amount)
    {
        List<Ingredient> searchIngredientsList = new List<Ingredient>();

        foreach (Ingredient ingredient in Ingredients)
        {
            if (ingredient.Amount <= amount)
            {
                searchIngredientsList.Add(ingredient);
            }
        }
        return searchIngredientsList;
    }
    public List<Ingredient> SearchByUnit(UnitEntity unit)
    {
        List<Ingredient> searchIngredientsList = new List<Ingredient>();

        foreach (Ingredient ingredient in Ingredients)
        {
            if (ingredient.UnitEntity == unit)
            {
                searchIngredientsList.Add(ingredient);
            }
        }
        return searchIngredientsList;
    }

    public void DeleteIngredient(Ingredient ingredientToDelete)
    {
        if (_ingredients != null)
        {
            foreach (Ingredient ingredient in _ingredients)
            {
                if (ingredient == ingredientToDelete)
                {
                    _ingredients.Remove(ingredient);
                    break;
                }
            }
        }
        else
        {
            throw new Exception("The ingredient list is null!");
        }
    }

    //====================Database============================
    //UPDATEEE
    public void UpdateIngredientProteinDb(int protein)
    {
        try
        {
            CurrentIngredient.Protein = protein;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's protein value isn't updated because the new value doesn't meet the criteria.");
        }
    }
    public void UpdateIngredientFatDb(int fat)
    {
        try
        {
            CurrentIngredient.Fat = fat;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's fat value isn't updated because the new value doesn't meet the criteria.");
        }
    }

    public void UpdateIngredientCarbsDb(int carbs)
    {
        try
        {
            CurrentIngredient.Carbs = carbs;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's carbs value isn't updated because the new value doesn't meet the criteria.");
        }
    }

    public void UpdateIngredientCostDb(double cost)
    {
        try
        {
            CurrentIngredient.Cost = cost;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's cost isn't updated because the new cost doesn't meet the criteria.");
        }
    }

    public void UpdateIngredientAmountDb(double amount)
    {
        try
        {
            CurrentIngredient.Amount = amount;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's amount isn't updated because the new amount doesn't meet the criteria.");
        }
    }

    public void UpdateIngredientCategoryDb(string category){
        try{
            CurrentIngredient.Category = category;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient category isn't updated because the new category doesn't meet the criteria");
        
        }
    }
    
    public void UpdateCurrentIngredientNameDb(string name)
    {
        try
        {
            CurrentIngredient.Name = name;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient name isn't updated because the new name doesn't meet the criteria");
        }
    }

    public void UpdateIngredientUnitDb(UnitEntity unit)
    {
        try
        {
            CurrentIngredient.UnitEntity = unit;
            _context.SaveChanges();
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("The ingredient's unit isn't updated because the new unit doesn't meet the criteria.");
        }
    }
    //SEARCHHH
    public List<Ingredient> SearchByAmountDb(double amount)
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
    public List<Ingredient> SearchByCostDb(int cost)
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
    public List<Ingredient> SearchByCarbsDb(int carbs)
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
    public List<Ingredient> SearchByFatDb(int fat)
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
    public List<Ingredient> SearchByProteinDb(int protein)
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
    public List<Ingredient> SearchByCategoryDb(string category)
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

    public List<Ingredient> SearchByUnitDb(UnitEntity unit)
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
        var existingUnit = _context.UnitEntities.FirstOrDefault(u => u.Unit == unit);
        if(existingUnit ==null){
            throw new ArgumentException("Unit does not exist");
        }
        return existingUnit;
    }

    //Specific keyword
    public Ingredient SearchByExactNameDB(string name)
    {
        var ingredientsWithExactName = _context.Ingredients
            .Where(w => w.Name.Equals(name))
            .FirstOrDefault();
            
        if(ingredientsWithExactName == null){
            throw new ArgumentException("Empty search by exactname DB");
        }
        return ingredientsWithExactName[0];
    }
    //Contains keyword
    public List<Ingredient> SearchByNameDb(string name)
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

    public void CreateIngredientDB(Ingredient ingredient)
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

    public void CreateUnitDB(UnitEntity unit)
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
    public void DeleteIngredientDb(Ingredient ingredient)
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