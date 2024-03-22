public class Ingredients
//For now we have these fields and properties
//there can be more added into the future.
{
    private string _name;
    private string _category;
    private string _protein;
    private string _fat;
    private string _sugar;
    private string? _carbs;
    private string? _amount;

    public Ingredients(string name, string category, string protein, string fat, string sugar, string carbs, string amount)
    {
        if (name == null || category == null || protein == null || fat == null || sugar == null || carbs == null || amount == null)
        {
            throw new ArgumentNullException();
        }
        _name = name;
        _category = category;
        _protein = protein;
        _fat = fat;
        _sugar = sugar;
        _carbs = carbs;
        _amount = amount;
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    public string Category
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