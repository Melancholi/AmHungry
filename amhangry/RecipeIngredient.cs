public class RecipeIngredient
{
    public double Quantity { get; set; }
    public Ingredient IngredientProperty { get; set; } //var name to be changed

    public int getCalories()
    {
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Calories);
    }

    public int getTotalProteins()
    {
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Protein);
    }
    public int getTotalFats()
    {
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Fat);
    }

    public int getTotalCarbs()
    {
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Carbs);
    }
}
