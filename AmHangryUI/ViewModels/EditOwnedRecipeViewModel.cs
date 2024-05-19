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
        public Recipe SelectedRecipe
        {
            get=> _selectedRecipe;
            set=> this.RaiseAndSetIfChanged(ref _selectedRecipe, value);
        }
        private string _recipeName;
        public string RecipeName
        {
            get => _recipeName;
            set => this.RaiseAndSetIfChanged(ref _recipeName, value);
        }

        private string _recipeDescription;
        public string RecipeDescription
        {
            get => _recipeDescription;
            set => this.RaiseAndSetIfChanged(ref _recipeDescription, value);
        }
        private Ingredient _selectedIngredient;
        
        public Ingredient SelectedIngredient
        {
            get => _selectedIngredient;
            set => this.RaiseAndSetIfChanged(ref _selectedIngredient, value);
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

            RecipeName = recipeToEdit.Name;
            RecipeDescription = recipeToEdit.Description;

            ConfirmEdit = ReactiveCommand.Create(UpdateRecipe);
        }

        public void UpdateRecipe(){
            RecipeController.UpdateRecipeDescriptionDB(RecipeDescription,SelectedRecipe);
            RecipeController.UpdateRecipeNameDB(RecipeName,SelectedRecipe);
            FlashMessage = "Method was called!";
        }
    }
}