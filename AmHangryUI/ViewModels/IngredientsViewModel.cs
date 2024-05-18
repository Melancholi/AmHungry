using System.Collections.Generic;
using System.Collections.ObjectModel;
using ReactiveUI;

namespace AmHangryUI.ViewModels;

public class IngredientsViewModel : ViewModelBase
{
    public IngredientController IngredientService;
    public string _flashMessage = null!;

    public string FlashMessage
    {
        get => _flashMessage;
        set => _flashMessage = value;
    }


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

        public void SuccessMessage()
    {
        FlashMessage = "You have deleted this ingredient successfully!";
    }

    public void CancelMessage()
    {
        FlashMessage = "You have cancelled deleting this ingredient!";
    }
}