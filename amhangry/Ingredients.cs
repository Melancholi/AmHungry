public class Ingredient
//For now we have these fields and properties
//there can be more added into the future.
{
    private string? _name;
    private string? _category;
    private string? _protein;
    private string? _fat;
    private string? _sugar;
    private string? _carbs;
    //The field value amount can be 1cup, 1 banana, ect
    private string? _amount;

    public Ingredient(string name, string category, string protein, string fat, string sugar, string carbs, string amount)
    {
        if (name == null || category == null || protein == null || fat == null || sugar == null || carbs == null || amount == null)
        {
            throw new ArgumentNullException();
        }
        this._name = name;
        this._category = category;
        this._protein = protein;
        this._fat = fat;
        this._sugar = sugar;
        this._carbs = carbs;
        this._amount = amount;
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    private string Category
    {
        get { return _category; }
        set { _category = value; }
    }
    private string Protein
    {
        get { return _protein; }
        set { _protein = value; }
    }
    private string Fat
    {
        get { return _fat; }
        set { _fat = value; }
    }
    private string Sugar
    {
        get { return _sugar; }
        set { _sugar = value; }
    }
    private string Carbs
    {
        get { return _carbs; }
        set { _carbs = value; }
    }
    private string Amount
    {
        get { return _amount; }
        set { _amount = value; }
    }

}