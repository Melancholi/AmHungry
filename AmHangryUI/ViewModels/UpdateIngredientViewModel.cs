using ReactiveUI;

namespace AmHangryUI.ViewModels;

public class UpdateIngredientViewModel : ViewModelBase
{
    public Ingredient _ingredient = null!;
    public Ingredient Ingredient
    {
        get => _ingredient;
        set => this.RaiseAndSetIfChanged(ref _ingredient, value);
    }
    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }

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
        Confirm = ReactiveCommand.Create(() => { });
        Cancel = ReactiveCommand.Create(() => { });
    }

    public void UpdateIngredient()
    {
        IngredientController.UpdateCurrentIngredientName(Ingredient.Name, Ingredient);
    }
}