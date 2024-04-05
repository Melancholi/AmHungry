public class RecipeIngredient
{
    public double Quantity { get; set; }
    public Ingredient IngredientProperty { get; set; } //var name to be changed

    public double getCalories()
    {
        return (Quantity / IngredientProperty.Amount) * IngredientProperty.Calories;
    }

    public double getTotalProteins()
    {
        return (Quantity / IngredientProperty.Amount) * IngredientProperty.Protein;
    }
    public double getTotalFats()
    {
        return (Quantity / IngredientProperty.Amount) * IngredientProperty.Fat;
    }

    public double getTotalCarbs()
    {
        return (Quantity / IngredientProperty.Amount) * IngredientProperty.Carbs;
    }
}
