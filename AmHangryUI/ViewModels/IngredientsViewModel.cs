using System.Collections.Generic;
using ReactiveUI;

namespace AmHangryUI.ViewModels;

public class IngredientsViewModel : ViewModelBase
{
    public IngredientController IngredientService;

    public IngredientsViewModel(IngredientController ingredientController)
    {
        IngredientService = ingredientController;
    }

    private List<Ingredient> PopulateIngredients()
    {
        List<Ingredient> ingredientsList = IngredientService.GetAllIngredientsDB();
        return ingredientsList;
    }

    public List<Ingredient> Ingredients => PopulateIngredients();

    public Ingredient _selectedIngredient;
    public Ingredient SelectedIngredient
    {
        get { return _selectedIngredient; }
        set
        {
            this.RaiseAndSetIfChanged(ref _selectedIngredient, value);
        }
    }
    
}