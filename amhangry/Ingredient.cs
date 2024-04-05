

using System.Data.SqlTypes;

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
    private string _amount;
    
    private const int character_limit = 50; //Subject to change

    public Ingredient(string name, string category, int protein, int fat, int carbs, double cost,string amount)
    {
        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category) || protein < 0 || fat < 0 || cost < 0 || carbs < 0 || string.IsNullOrEmpty(amount))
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

    public string Name
    {
        get { return _name; }
        set { 
            CheckIfNullOrEmpty(value, "name");
            CheckIfPassCharacterLimit(value, "name");
            _name = value; }
    }
    public string Category
    {
        get { return _category; }
        set { 
            CheckIfNullOrEmpty(value, "category");
            CheckIfPassCharacterLimit(value, "category");
            _category = value; }
    }
    public int Protein
    {
        get { return _protein; }
        set { 
            CheckIfNegativeNumberInt(value, "protein");
            _protein = value; }
    }
    public int Fat
    {
        get { return _fat; }
        set { 
            CheckIfNegativeNumberInt(value, "fat");
            _fat = value; }
    }
    public int Carbs
    {
        get { return _carbs; }
        set { 
            CheckIfNegativeNumberInt(value, "carbs");
            _carbs = value; }
    }
    public string Amount
    {
        get { return _amount; }
        set { 
            CheckIfNullOrEmpty(value, "amount");
            CheckIfPassCharacterLimit(value, "amount");
            _amount = value; }
    }
    public double Cost 
    {
        get{ return _cost;}
        set{
            CheckIfNegativeNumberDouble(value, "cost");
            _cost = value; }
        
    }

    public double ConvertCost(double amount) 
    {
        
        return 1;
    }

    private void CheckIfNegativeNumberInt(int value, string field){
        if(value < 0){
            throw new ArgumentException("The " + field + " field cannot be negative!");
        }
    }

    private void CheckIfNegativeNumberDouble(double value, string field){
        if(value < 0){
            throw new ArgumentException("The " + field + " field cannot be negative!");
        }
    }



    private void CheckIfNullOrEmpty(string value, string field){
        if (string.IsNullOrEmpty(value)){
            throw new ArgumentException("The " + field + " of an ingredient cannot be null, nor empty!");
        }
    }

    private void CheckIfPassCharacterLimit(string value, string field){
        if( value.Length > character_limit){
            throw new ArgumentException("The " + field + " of an ingredient cannot pass the character limit of : " + character_limit);
        }
    }


    //Limit also the amount of the nutriments? eg: protein, carbs, etc.
}