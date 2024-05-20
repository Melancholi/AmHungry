using System.Collections.ObjectModel;
using ReactiveUI;
using Avalonia.Threading;
namespace AmHangryUI.ViewModels
{
    public class EditOwnedRecipeViewModel : ViewModelBase
    {
        private Recipe _selectedRecipe;
        private string _recipeName;
        private string _recipeDescription;
        private double _preparationTime;
        private double _cookingTime;
        private int _servings;
        private string _recipeInstruction;
        private string _recipeTag;
        private int _quantity;
        private string _message;
        private ObservableCollection<Instruction> _recipeInstructions;

        private ObservableCollection<Tag> _recipeTags;
        private ObservableCollection<RecipeIngredient> _recipeIngredients;

        private Ingredient _selectedIngredient;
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
            get=> _recipeTag;
            set=> this.RaiseAndSetIfChanged(ref _recipeTag,value);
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
            set => this.RaiseAndSetIfChanged(ref _recipeTags,value);
        }
        public ObservableCollection<RecipeIngredient> RecipeIngredients
        {
            get => _recipeIngredients;
            set => this.RaiseAndSetIfChanged(ref _recipeIngredients ,value);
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
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveInstructionCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddTagCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveTagCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddIngredientCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveIngredientCommand { get; }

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
            RemoveInstructionCommand = ReactiveCommand.Create(RemoveInstruction);

            AddTagCommand = ReactiveCommand.Create(AddTag);
            RemoveTagCommand = ReactiveCommand.Create(RemoveTag);

            AddIngredientCommand = ReactiveCommand.Create(AddRecipeIngredient);
            RemoveIngredientCommand = ReactiveCommand.Create(RemoveRecipeIngredient);
            ConfirmEditRecipe = ReactiveCommand.Create(() => {});
            CancelEditRecipe = ReactiveCommand.Create(() => {});
        }
        public void UpdateRecipe()
        {   
            if(SelectedRecipe.Description != RecipeDescription)
                RecipeController.UpdateRecipeDescriptionDB(RecipeDescription, SelectedRecipe);
            if(SelectedRecipe.Name != RecipeName)
                RecipeController.UpdateRecipeNameDB(RecipeName, SelectedRecipe);
            if(SelectedRecipe.CookingTime != RecipeCookTime)
                RecipeController.UpdateCookingTimeDB(RecipeCookTime, SelectedRecipe);
            if(SelectedRecipe.PreparationTime != RecipePrepTime)
                RecipeController.UpdatePreparationTimeDB(RecipePrepTime, SelectedRecipe);
            if(SelectedRecipe.Servings != RecipeServings)
                RecipeController.UpdateRecipeServingDB(RecipeServings, SelectedRecipe);
            RecipeController.UpdateRecipeInstructionsDB(RecipeInstructions.ToList(), SelectedRecipe);           
            RecipeController.UpdateRecipeTagsDB(RecipeTags.ToList(), SelectedRecipe);
            RecipeController.UpdateRecipeIngredientsDB(RecipeIngredients.ToList(),SelectedRecipe);             
        }

        private void AddInstruction()
        {   
            foreach(Instruction instruction in RecipeInstructions){
                if(instruction.Step.ToLower() == RecipeInstruction.ToLower()){
                    Message = "Cannot add an instruction already in the recipe!";
                    return;  
                }
            }
            if (!string.IsNullOrWhiteSpace(RecipeInstruction))
            {
                RecipeInstructions.Add(new Instruction(RecipeInstruction));
                RecipeInstruction = "";
                Message = "Instruction added!";
            }
            else
            {
                Message = "Unable to add instruction.";
            }
        }

        private void RemoveInstruction()
        {
            if (RecipeInstructions.Any())
            {
                RecipeInstructions.RemoveAt(RecipeInstructions.Count - 1);
                Message = "Instruction removed.";
            }
        }

        private void AddTag()
        {   
            foreach(Tag tag in RecipeTags){
                if(RecipeTag.ToLower() == tag.Name.ToLower()){
                    Message = "Cannot add a tag already in the recipe!";
                    return;  
                }
            }
            if (!string.IsNullOrWhiteSpace(RecipeTag)){
                RecipeTags.Add(new Tag(RecipeTag));
                RecipeTag = "";
            }else{
                Message = "A tag cannot be null!";
            }
        }

        private void RemoveTag()
        {
            if (RecipeTags.Count > 0)
            {
                RecipeTags.RemoveAt(RecipeTags.Count - 1);
            }
        }

        public void AddRecipeIngredient()
        {   
            foreach(RecipeIngredient RecipeIng in RecipeIngredients){
                if(RecipeIng.Ingredient.Name.ToLower() == SelectedIngredient.Name.ToLower()){
                    Message = "Cannot add an ingredient already in the recipe!";
                    return;  
                }
            }
            RecipeIngredient ri = new RecipeIngredient
            {
                Ingredient = SelectedIngredient
            };
            SelectedIngredient = new RecipeIngredient().Ingredient;
            ri.Quantity = Quantity;
            Quantity=0;
            RecipeIngredients.Add(ri);
            Message="";
        }

        public void RemoveRecipeIngredient()
        {
            if (RecipeIngredients.Count > 0)
            {
                RecipeIngredients.RemoveAt(RecipeIngredients.Count  - 1);
            }   
        }
    }
}
