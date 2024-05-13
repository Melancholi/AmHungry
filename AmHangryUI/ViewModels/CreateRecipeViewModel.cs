using System.Collections.Generic;
using System.Net.NetworkInformation;
using ReactiveUI;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class CreateRecipeViewModel : ViewModelBase
    {
        public RecipeController recipeController;
        public IngredientController ingredientController;

        private string _recipeName;
        private string _recipeDescription;
        private int _preparationTime;
        private int _cookingTime;
        private string _instructions;
        private string _tags;

        public string RecipeName
        {
            get => _recipeName;
            set => this.RaiseAndSetIfChanged(ref _recipeName, value);
        }

        public string RecipeDescription
        {
            get => _recipeDescription;
            set => this.RaiseAndSetIfChanged(ref _recipeDescription, value);
        }

        public int PreparationTime
        {
            get => _preparationTime;
            set => this.RaiseAndSetIfChanged(ref _preparationTime, value);
        }

        public int CookingTime
        {
            get => _cookingTime;
            set => this.RaiseAndSetIfChanged(ref _cookingTime, value);
        }

        public string Instructions
        {
            get => _instructions;
            set => this.RaiseAndSetIfChanged(ref _instructions, value);
        }

        public string Tags
        {
            get => _tags;
            set => this.RaiseAndSetIfChanged(ref _tags, value);
        }

        public ReactiveCommand<Unit, Unit> CreateRecipeCommand { get; }

        public CreateRecipeViewModel(RecipeController rc, IngredientController ic)
        {
            recipeController = rc;
            ingredientController = ic;

        }
        private List<Ingredient> PopulateIngredients()
        {
            List<Ingredient> ingredientsList = ingredientController.GetAllIngredientsDB();
            return ingredientsList;
        }

        public List<Ingredient> Ingredients => PopulateIngredients();

        private void CreateRecipe()
        {

        }
    }
}