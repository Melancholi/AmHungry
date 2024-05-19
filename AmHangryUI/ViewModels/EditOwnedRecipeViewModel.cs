using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Reactive.Linq;
using DynamicData;

namespace AmHangryUI.ViewModels
{
    public class EditOwnedRecipeViewModel : ViewModelBase
    {
        public RecipeController RecipeController;
        public IngredientController IngredientController;

        private Recipe _selectedRecipe;
        
        private string _recipeName;
        private int _servings;
        private double? _cookingTime;
        private double? _preparationTime;
        private string _recipeDescription;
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

        
        public double? RecipePrepTime
        {
            get => _preparationTime;
            set => this.RaiseAndSetIfChanged(ref _preparationTime, value);
        }

        
        public double? RecipeCookTime
        {
            get => _cookingTime;
            set => this.RaiseAndSetIfChanged(ref _cookingTime, value);
        }

        
        public int RecipeServings
        {
            get => _servings;
            set => this.RaiseAndSetIfChanged(ref _servings, value);
        }
        private Ingredient _selectedIngredient;
        
        public Ingredient SelectedIngredient
        {
            get => _selectedIngredient;
            set => this.RaiseAndSetIfChanged(ref _selectedIngredient, value);
        }

        public Recipe SelectedRecipe
        {
            get=> _selectedRecipe;
            set=> this.RaiseAndSetIfChanged(ref _selectedRecipe, value);
        }
        private string _flashMessage;
        public string FlashMessage
        {
            get => _flashMessage;
            set=> this.RaiseAndSetIfChanged(ref _flashMessage,value);
        }
        public ObservableCollection<Instruction> InstructionsItems { get; set; }
        public ObservableCollection<Tag> TagsItems { get; set; }
        public ObservableCollection<RecipeIngredient> RecipeIngredientsItems { get; set; }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> ConfirmEdit { get; }
        // public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddInstructionCommand { get; }
        // public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddTagCommand { get; }
        // public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddRecipeIngredientCommand { get; }
        // public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveInstructionCommand { get; }
        // public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveTagCommand { get; }
        // public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveRecipeIngredientCommand { get; }

        public EditOwnedRecipeViewModel(Recipe recipeToEdit,RecipeController rc, IngredientController ig){
            RecipeController = rc;
            IngredientController = ig;
            SelectedRecipe = recipeToEdit;

            //I'm doing it this way to make the data already be shown in the
            //input fields, so you have the option to leave it as is or add something
            RecipeName = recipeToEdit.Name;
            RecipeDescription = recipeToEdit.Description;
            RecipeCookTime = recipeToEdit.CookingTime;
            RecipePrepTime = recipeToEdit.PreparationTime;
            RecipeServings = recipeToEdit.Servings;

            ConfirmEdit = ReactiveCommand.Create(UpdateRecipe);
        }

        public void UpdateRecipe(){
            RecipeController.UpdateRecipeDescriptionDB(RecipeDescription,SelectedRecipe);
            RecipeController.UpdateRecipeNameDB(RecipeName,SelectedRecipe);
            //Doesn't seem to be updating right, might have to do with casting
            RecipeController.UpdateCookingTimeDB((double)RecipeCookTime,SelectedRecipe);
            RecipeController.UpdatePreparationTimeDB((double)RecipePrepTime,SelectedRecipe);
            RecipeController.UpdateRecipeServingDB(RecipeServings,SelectedRecipe);
            FlashMessage = "Updated data!";
        }
    }
}