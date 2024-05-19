using AmHangryUI.ViewModels;

namespace AmHangryUI;

public class UpdateIngredientViewModel : ViewModelBase
{
    public Ingredient _ingredient = null!;
    public Ingredient Ingredient
    {
        get => _ingredient;
        set => _ingredient = value;
    }

    public IngredientController _ingredientController = null!;
    public IngredientController IngredientController
    {
        get => _ingredientController;
        set => _ingredientController = value;
    }

    public UpdateIngredientViewModel(Ingredient ingredient, IngredientController ingredientController)
    {   
        Ingredient = ingredient;
        IngredientController = ingredientController;
    }
}