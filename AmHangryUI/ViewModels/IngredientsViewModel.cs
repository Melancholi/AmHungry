using System.Collections.Generic;
using System.Collections.ObjectModel;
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

    public ObservableCollection<Ingredient> IngredientList => new ObservableCollection<Ingredient>(PopulateIngredients());

    
}