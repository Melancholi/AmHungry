namespace AmHangryUI.ViewModels;

public class IngredientsModificationViewModel : ViewModelBase
{
    IngredientController ingCon = null!;
    public IngredientsModificationViewModel(IngredientController ingredientController)
    {
        ingCon = ingredientController;
    }

    
}