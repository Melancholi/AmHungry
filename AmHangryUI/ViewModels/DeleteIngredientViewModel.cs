using ReactiveUI;

namespace AmHangryUI.ViewModels;

public class DeleteIngredientViewModel : ViewModelBase
{
    private Ingredient _ingredient = null!;

    public Ingredient Ingredient
    {
        get => _ingredient;
        set => _ingredient = value;
    }
    
    private IngredientController _ingredientController = null!;

    public IngredientController IngredientController
    {
        get => _ingredientController;
        set => _ingredientController = value;
    }

    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }

    public DeleteIngredientViewModel(Ingredient ingredient, IngredientController ingredientController)
    {
        Ingredient = ingredient;
        IngredientController = ingredientController;

        Confirm = ReactiveCommand.Create(() => { });
        Cancel = ReactiveCommand.Create(() => { });
    }

    public void DeleteIngredient(Ingredient ingredient)
    {
        IngredientController.DeleteIngredient(ingredient);
    }
}