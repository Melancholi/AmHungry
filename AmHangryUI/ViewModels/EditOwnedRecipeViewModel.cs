using System.Collections.ObjectModel;
using ReactiveUI;
namespace AmHangryUI.ViewModels
{
    public class EditOwnedRecipeViewModel : ViewModelBase
    {
        private Recipe _selectedRecipe = null!;
        private string _recipeName = null!;
        private string _recipeDescription = null!;
        private double _preparationTime;
        private double _cookingTime;
        private int _servings;
        private string _recipeInstruction = null!;
        private string _recipeTag = null!;
        private int _quantity;
        private string _message = null!;
        private ObservableCollection<Instruction> _recipeInstructions = null!;

        private ObservableCollection<Tag> _recipeTags = null!;
        private ObservableCollection<RecipeIngredient> _recipeIngredients = null!;

        private Ingredient _selectedIngredient = null!;
        public RecipeController RecipeController { get; }
        public IngredientController IngredientController { get; }
        public Recipe SelectedRecipe
        {
            get => _selectedRecipe;
            set => this.RaiseAndSetIfChanged(ref _selectedRecipe, value);
        }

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

        public double RecipePrepTime
        {
            get => _preparationTime;
            set => this.RaiseAndSetIfChanged(ref _preparationTime, value);
        }

        public double RecipeCookTime
        {
            get => _cookingTime;
            set => this.RaiseAndSetIfChanged(ref _cookingTime, value);
        }

        public int RecipeServings
        {
            get => _servings;
            set => this.RaiseAndSetIfChanged(ref _servings, value);
        }

        public string RecipeInstruction
        {
            get => _recipeInstruction;
            set => this.RaiseAndSetIfChanged(ref _recipeInstruction, value);
        }
        public string RecipeTag
        {
            get => _recipeTag;
            set => this.RaiseAndSetIfChanged(ref _recipeTag, value);
        }
        public int Quantity
        {
            get => _quantity;
            set => this.RaiseAndSetIfChanged(ref _quantity, value);
        }
        public ObservableCollection<Instruction> RecipeInstructions
        {
            get => _recipeInstructions;
            set => this.RaiseAndSetIfChanged(ref _recipeInstructions, value);
        }
        public ObservableCollection<Tag> RecipeTags
        {
            get => _recipeTags;
            set => this.RaiseAndSetIfChanged(ref _recipeTags, value);
        }
        public ObservableCollection<RecipeIngredient> RecipeIngredients
        {
            get => _recipeIngredients;
            set => this.RaiseAndSetIfChanged(ref _recipeIngredients, value);
        }
        public Ingredient SelectedIngredient
        {
            get => _selectedIngredient;
            set => this.RaiseAndSetIfChanged(ref _selectedIngredient, value);

        }
        private List<Ingredient> PopulateIngredients()
        {
            List<Ingredient> ingredientsList = IngredientController.GetAllIngredientsDB();
            return ingredientsList;
        }
        public List<Ingredient> IngredientsAvailable => PopulateIngredients();
        public string Message
        {
            get => _message;
            set => this.RaiseAndSetIfChanged(ref _message, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddInstructionCommand { get; }
        public ReactiveCommand<Instruction, System.Reactive.Unit> RemoveInstructionCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddTagCommand { get; }
        public ReactiveCommand<Tag, System.Reactive.Unit> RemoveTagCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddIngredientCommand { get; }
        public ReactiveCommand<RecipeIngredient, System.Reactive.Unit> RemoveIngredientCommand { get; }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> ConfirmEditRecipe { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> CancelEditRecipe { get; }
        public EditOwnedRecipeViewModel(Recipe recipeToEdit, RecipeController recipeController, IngredientController ingredientController)
        {
            RecipeController = recipeController;
            IngredientController = ingredientController;
            SelectedRecipe = recipeToEdit;

            RecipeName = recipeToEdit.Name;
            RecipeDescription = recipeToEdit.Description;
            
            RecipePrepTime = (double)recipeToEdit.PreparationTime;
            RecipeCookTime = (double)recipeToEdit.CookingTime;
            RecipeServings = recipeToEdit.Servings;
            RecipeInstructions = new ObservableCollection<Instruction>(recipeToEdit.Instructions);
            RecipeTags = new ObservableCollection<Tag>(recipeToEdit.Tags);
            RecipeIngredients = new ObservableCollection<RecipeIngredient>(recipeToEdit.RecipeIngredients);

            AddInstructionCommand = ReactiveCommand.Create(AddInstruction);
            RemoveInstructionCommand = ReactiveCommand.Create<Instruction>(RemoveInstruction);

            AddTagCommand = ReactiveCommand.Create(AddTag);
            RemoveTagCommand = ReactiveCommand.Create<Tag>(RemoveTag);

            AddIngredientCommand = ReactiveCommand.Create(AddRecipeIngredient);
            RemoveIngredientCommand = ReactiveCommand.Create<RecipeIngredient>(RemoveRecipeIngredient);
            ConfirmEditRecipe = ReactiveCommand.Create(() => { });
            CancelEditRecipe = ReactiveCommand.Create(() => { });
        }
        public bool UpdateRecipe()
        {
            try
            {
                if (SelectedRecipe.Description != RecipeDescription)
                    RecipeController.UpdateRecipeDescriptionDB(RecipeDescription, SelectedRecipe);
                if (SelectedRecipe.Name != RecipeName)
                    RecipeController.UpdateRecipeNameDB(RecipeName, SelectedRecipe);
                if (SelectedRecipe.CookingTime != RecipeCookTime)
                    RecipeController.UpdateCookingTimeDB(RecipeCookTime, SelectedRecipe);
                if (SelectedRecipe.PreparationTime != RecipePrepTime)
                    RecipeController.UpdatePreparationTimeDB(RecipePrepTime, SelectedRecipe);
                if (SelectedRecipe.Servings != RecipeServings)
                    RecipeController.UpdateRecipeServingDB(RecipeServings, SelectedRecipe);
                RecipeController.UpdateRecipeInstructionsDB(RecipeInstructions.ToList(), SelectedRecipe);
                RecipeController.UpdateRecipeTagsDB(RecipeTags.ToList(), SelectedRecipe);
                RecipeController.UpdateRecipeIngredientsDB(RecipeIngredients.ToList(), SelectedRecipe);

                return true;
            }
            catch (Exception e)
            {
                Message=e.Message;
                return false;
            }
        }

        private void AddInstruction()
        {
            RecipeInstructions.Add(new Instruction(RecipeInstruction));
            RecipeInstruction = "";
        }

        private void RemoveInstruction(Instruction instruction)
        {
            if (RecipeInstructions.Any())
            {
                RecipeInstructions.Remove(instruction);
            }
        }

        private void AddTag()
        {

            RecipeTags.Add(new Tag(RecipeTag));
            RecipeTag = "";
        }

        private void RemoveTag(Tag tag)
        {
            if (RecipeTags.Count > 0)
            {
                RecipeTags.Remove(tag);
            }
        }

        public void AddRecipeIngredient()
        {
            RecipeIngredient recipeIngredient = new RecipeIngredient
            {
                Ingredient = SelectedIngredient
            };
            SelectedIngredient = new RecipeIngredient().Ingredient;
            recipeIngredient.Quantity = Quantity;
            Quantity = 0;
            RecipeIngredients.Add(recipeIngredient);
        }

        public void RemoveRecipeIngredient(RecipeIngredient recipeIngredient)
        {
            if (RecipeIngredients.Count > 0)
            {
                RecipeIngredients.Remove(recipeIngredient);
            }
        }
    }
}
