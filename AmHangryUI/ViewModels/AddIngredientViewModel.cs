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
    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set => this.RaiseAndSetIfChanged(ref _name, value);
    }

    private string _category = string.Empty;
    public string Category
    {
        get => _category;
        set => this.RaiseAndSetIfChanged(ref _category, value);
    }

    private int _protein;
    public int Protein
    {
        get => _protein;
        set => this.RaiseAndSetIfChanged(ref _protein, value);
    }

    private int _fat;
    public int Fat
    {
        get => _fat;
        set => this.RaiseAndSetIfChanged(ref _fat, value);
    }

    private int _carbs;
    public int Carbs
    {
        get => _carbs;
        set => this.RaiseAndSetIfChanged(ref _carbs, value);
    }

    private double _cost;
    public double Cost
    {
        get => _cost;
        set => this.RaiseAndSetIfChanged(ref _cost, value);
    }

    private double _amount;
    public double Amount
    {
        get => _amount;
        set => this.RaiseAndSetIfChanged(ref _amount, value);
    }

    private string _ingUnit = null!;
    public string IngUnit
    {
        get => _ingUnit;
        set => this.RaiseAndSetIfChanged(ref _ingUnit, value);
    }

    private string _message = string.Empty;
    public string Message
    {
        get => _message;
        set => this.RaiseAndSetIfChanged(ref _message, value);
    }

    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }
    public AddIngredientViewModel(IngredientController ingredientController)
    {
        IngredientController = ingredientController;
        Confirm = ReactiveCommand.Create(() => { });
        Cancel = ReactiveCommand.Create(() => { });
    }

    public bool AddIngredient()
    {
        try
        {
            UnitEntity unit = new UnitEntity();
            if (IngUnit == "Gram")
            {
                unit.UnitEntityId = 1;
                unit.Unit = Unit.Gram;
            }
            else if (IngUnit == "Kilogram")
            {
                unit.UnitEntityId = 2;
                unit.Unit = Unit.Kilogram;
            }
            else if (IngUnit == "Milliliter")
            {
                unit.UnitEntityId = 3;
                unit.Unit = Unit.Milliliter;
            }
            else if (IngUnit == "Liter")
            {
                unit.UnitEntityId = 4;
                unit.Unit = Unit.Liter;
            }
            else
            {
                throw new ArgumentException("Invalid Unit value, try 'Gram', 'Kilogram', 'Milliliter' or 'Liter'");
            }

            UnitEntity unitToAdd = IngredientController.ReturnExistingEntitiyUnit(unit.Unit);

            Ingredient ingredientToAdd = new Ingredient(Name, Category, Protein, Fat, Carbs, Cost, Amount, unitToAdd);
            IngredientController.CreateIngredient(ingredientToAdd);
            return true;
        }
        catch(ArgumentException e)
        {
            Message = e.Message;
            return false;
        }
    }
}