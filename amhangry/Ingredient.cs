

using System.Collections;
using System.Data.SqlTypes;
using UserNameSpace;

public class Ingredient
//For now we have these fields and properties
//there can be more added into the future.
{
    private string _name;
    private string _category;
    private int _protein;
    private int _fat;
    private int _carbs;
    private double _cost;
    private double _amount;
    private Unit _unit;


    private const int character_limit = 50; //Subject to change

    public Ingredient(string name, string category, int protein, int fat, int carbs, double cost, double amount, Unit unit)
    {
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category) || protein < 0 || fat < 0 || cost < 0 || carbs < 0 || amount < 0 || !Enum.IsDefined(typeof(Unit), unit))
        {
            throw new ArgumentNullException("Error in the ingredient constructor. Either the fields are null or under 0!");
        }
        _name = name;
        _category = category;
        _protein = protein;
        _fat = fat;
        _carbs = carbs;
        _cost = cost;
        _amount = amount;
    }
    public double CostConversion(Unit unit, double inputAmount)
    {
        if (_unit == unit)
        {
            if (inputAmount > _amount)
            {
                // Handle the case where inputAmount is higher than _amount
                // For example, return a converted cost with an increase
                return _cost * (inputAmount / _amount);
            }
            else
            {
                // Handle the case where inputAmount is lower than or equal to _amount
                // For example, return a converted cost with a decrease
                return _cost * (inputAmount / _amount);
            }
        }
        else
        {
            return 0;
        }
    }
    public string Name
    {
        get { return _name; }
        set
        {
            CheckIfNullOrEmpty(value, "name");
            CheckIfPassCharacterLimit(value, "name");
            _name = value;
        }
    }
    public string Category
    {
        get { return _category; }
        set
        {
            CheckIfNullOrEmpty(value, "category");
            CheckIfPassCharacterLimit(value, "category");
            _category = value;
        }
    }
    public int Protein
    {
        get { return _protein; }
        set
        {
            CheckIfNegativeNumberInt(value, "protein");
            _protein = value;
        }
    }
    public int Fat
    {
        get { return _fat; }
        set
        {
            CheckIfNegativeNumberInt(value, "fat");
            _fat = value;
        }
    }
    public int Carbs
    {
        get { return _carbs; }
        set
        {
            CheckIfNegativeNumberInt(value, "carbs");
            _carbs = value;
        }
    }
    public double Amount
    {
        get { return _amount; }
        set
        {
            CheckIfNegativeNumberDouble(value, "amount");
            _amount = value;
        }
    }
    public double Cost
    {
        get { return _cost; }
        set
        {
            CheckIfNegativeNumberDouble(value, "cost");
            _cost = value;
        }

    }

    public Unit IngredientUnit
    {
        get { return _unit; }
        set
        {

            if (Enum.IsDefined(typeof(Unit), value)) // Check if the value is a valid Unit enum value
            {
                _unit = value;
            }
            else
            {
                throw new ArgumentException("Error setting up the unit field");
            }

        }
    }

    public int Calories
    {
        get
        {
            int proteinCalories = Protein * 4;
            int fatCalories = Fat * 9;
            int carbCalories = Carbs * 4;

            return proteinCalories + fatCalories + carbCalories;
        }
    }

    public void UnitConversion()
    {
        switch (_unit)
        {
            case Unit.Gram:
                _unit = Unit.Kilogram;
                _amount = Math.Round(_amount / 1000, 2); // round to 2 decimal
                break;

            case Unit.Kilogram:
                _unit = Unit.Gram;
                _amount = _amount * 1000;
                break;

            case Unit.Milliliter:
                _unit = Unit.Liter;
                _amount = Math.Round(_amount / 1000, 2);
                break;

            case Unit.Liter:
                _unit = Unit.Milliliter;
                _amount = _amount * 1000;
                break;
        }
    }
    private void CheckIfNegativeNumberInt(int value, string field)
    {
        if (value < 0)
        {
            throw new ArgumentException("The " + field + " field cannot be negative!");
        }
    }

    private void CheckIfNegativeNumberDouble(double value, string field)
    {
        if (value < 0)
        {
            throw new ArgumentException("The " + field + " field cannot be negative!");
        }
    }



    private void CheckIfNullOrEmpty(string value, string field)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException("The " + field + " of an ingredient cannot be null, nor empty!");
        }
    }

    private void CheckIfPassCharacterLimit(string value, string field)
    {
        if (value.Length > character_limit)
        {
            throw new ArgumentException("The " + field + " of an ingredient cannot pass the character limit of : " + character_limit);
        }
    }


    //Limit also the amount of the nutriments? eg: protein, carbs, etc.
}