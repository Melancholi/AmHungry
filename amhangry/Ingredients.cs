public class Ingredient
//For now we have these fields and properties
//there can be more added into the future.
{
    private string? name;
    private string? category;
    private string? protein;
    private string? fat;
    private string? sugar;
    private string? carbs;
    //The field value amount can be 1cup, 1 banana, ect
    private string? amount;

    public Ingredient(string name, string category, string protein, string fat, string sugar, string carbs, string amount)
    {
        if (name == null || category == null || protein == null || fat == null || sugar == null || carbs == null || amount == null)
        {
            throw new ArgumentNullException();
        }
        this.name = name;
        this.category = category;
        this.protein = protein;
        this.fat = fat;
        this.sugar = sugar;
        this.carbs = carbs;
        this.amount = amount;
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }
    private string Category
    {
        get { return category; }
        set { category = value; }
    }
    private string Protein
    {
        get { return protein; }
        set { protein = value; }
    }
    private string Fat
    {
        get { return fat; }
        set { fat = value; }
    }
    private string Sugar
    {
        get { return sugar; }
        set { sugar = value; }
    }
    private string Carbs
    {
        get { return carbs; }
        set { carbs = value; }
    }
    private string Amount
    {
        get { return amount; }
        set { amount = value; }
    }

}