using AmHangryUI.ViewModels;
using ReactiveUI;

namespace AmHangryUI.ViewModels;

public class AddIngredientViewModel : ViewModelBase
{
    private IngredientController _ingredientController = null!;
    public IngredientController IngredientController
    {
        get => _ingredientController;
        set => _ingredientController = value;
    }

    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }
    public AddIngredientViewModel(IngredientController ingredientController)
    {
        IngredientController = ingredientController;
        Confirm = ReactiveCommand.Create(() => { });
        Cancel = ReactiveCommand.Create(() => { });
    }
}