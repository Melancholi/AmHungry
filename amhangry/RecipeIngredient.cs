public class RecipeIngredient
{
    public double Quantity { get; set; }
    public Ingredient IngredientProperty { get; set; } //var name to be changed

    public int GetCalories()
    {
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Calories);
    }

    public int GetTotalProteins()
    {
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Protein);
    }
    public int GetTotalFats()
    {
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Fat);
    }

    public int GetTotalCarbs()
    {
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Carbs);
    }

    public double getTotalPrice()
    {
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Cost);
    }
}
