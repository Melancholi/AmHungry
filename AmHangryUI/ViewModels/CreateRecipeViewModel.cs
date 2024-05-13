using Humanizer;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Reactive;
using UserNameSpace;
namespace AmHangryUI.ViewModels
{
    public class CreateRecipeViewModel : ViewModelBase{
        
        public RecipeController RecipeController;

        public IngredientController IngredientController;
        private string _recipeName = string.Empty;
        public string RecipeName
        {
            get => _recipeName;
            set => this.RaiseAndSetIfChanged(ref _recipeName, value);
        }

        private string _recipeDescription = string.Empty;
        public string RecipeDescription
        {
            get => _recipeDescription;
            set => this.RaiseAndSetIfChanged(ref _recipeDescription, value);
        }

        private double _prepTime = 0;
        public double PrepTime
        {
            get => _prepTime;
            set => this.RaiseAndSetIfChanged(ref _prepTime, value);
        }

        private double _cookTime = 0;
        public double CookTime
        {
            get => _cookTime;
            set => this.RaiseAndSetIfChanged(ref _cookTime, value);
        }

        private int _servings = 0;
        public int Servings
        {
            get => _servings;
            set => this.RaiseAndSetIfChanged(ref _servings, value);
        }

        private ObservableCollection<Instruction> _instructions = new ObservableCollection<Instruction>();
        public ObservableCollection<Instruction> Instructions
        {
            get => _instructions;
            set => this.RaiseAndSetIfChanged(ref _instructions, value);
        }

        private ObservableCollection<Tag> _tags = new ObservableCollection<Tag>();
        public ObservableCollection<Tag> Tags
        {
            get => _tags;
            set => this.RaiseAndSetIfChanged(ref _tags, value);
        }

        // private ObservableCollection<Ingredient> _ingredients = new ObservableCollection<Ingredient>();
        // public ObservableCollection<Ingredient> Ingredients
        // {
        //     get => _ingredients;
        //     set => this.RaiseAndSetIfChanged(ref _ingredients, value);
        // }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddInstructionCommand { get; }        
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveInstructionCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveTagCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddTagCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> CreateRecipeCommand { get; }

        private List<Ingredient> PopulateIngredients()
        {
            List<Ingredient> ingredientList = IngredientController.GetAllIngredientsDB();
            return ingredientList;
        }

        public List<Ingredient> Ingredients => PopulateIngredients();
        public CreateRecipeViewModel(RecipeController rc, IngredientController ic)
        {
            RecipeController =rc;
            IngredientController = ic;    
        }
    }

}