public class RecipeIngredient
{
    public int RecipeIngredientId{get;set;}
    public int RecipeId{get;set;}
    public Recipe Recipe{get;set;}

    public int IngredientId{get;set;}

    //properties

    /// <summary>
    /// Gets or sets the quantity (in grams/kg/ml/L) of the ingredient.
    /// </summary>
    public double Quantity { get; set; }

    /// <summary>
    /// Gets or sets the ingredient object.
    /// </summary>
    public Ingredient? IngredientProperty { get; set; }

    /// <summary>
    /// Calculates and returns the total calories contributed by the ingredient based on its quantity.
    /// </summary>
    /// <returns>The total calories contributed by the ingredient.</returns>
    public int GetCalories()
    {
        if (IngredientProperty == null)
        {
            throw new ArgumentException("IngredientProperty cannot be null.");
        }
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Calories);
    }

    /// <summary>
    /// Calculates and returns the total proteins contributed by the ingredient based on its quantity.
    /// </summary>
    /// <returns>The total proteins contributed by the ingredient.</returns>
    public int GetTotalProteins()
    {
        if (IngredientProperty == null)
        {
            throw new ArgumentException("IngredientProperty cannot be null.");
        }
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Protein);
    }

    /// <summary>
    /// Calculates and returns the total fats contributed by the ingredient based on its quantity.
    /// </summary>
    /// <returns>The total fats contributed by the ingredient.</returns>
    public int GetTotalFats()
    {
        if (IngredientProperty == null)
        {
            throw new ArgumentException("IngredientProperty cannot be null.");
        }
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Fat);
    }

    /// <summary>
    /// Calculates and returns the total carbs contributed by the ingredient based on its quantity.
    /// </summary>
    /// <returns>The total carbs contributed by the ingredient.</returns>
    public int GetTotalCarbs()
    {
        if (IngredientProperty == null)
        {
            throw new ArgumentException("IngredientProperty cannot be null.");
        }
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Carbs);
    }

    /// <summary>
    /// Calculates and returns the total cost of the ingredient based on its quantity.
    /// </summary>
    /// <returns>The total cost of the ingredient.</returns>
    public double GetTotalPrice()
    {
        if (IngredientProperty == null)
        {
            throw new ArgumentException("IngredientProperty cannot be null.");
        }
        return (int)Math.Round((Quantity / IngredientProperty.Amount) * IngredientProperty.Cost);
    }
}