using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;

namespace AmHangryUI.ViewModels
{
    public class CreateRecipeViewModel : ViewModelBase
    {
        public RecipeController recipeController;
        public IngredientController ingredientController;

        public User loggedUser;
        private string _recipeName;
        private string _recipeDescription;
        private int _preparationTime;
        private int _cookingTime;
        private string _instructions;
        private string _tag;
        private int _servings;
        private int _quantity;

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

        public string Tag
        {
            get => _tag;
            set => this.RaiseAndSetIfChanged(ref _tag, value);
        }

        public int Servings
        {
            get => _servings;
            set => this.RaiseAndSetIfChanged(ref _servings, value);
        }
        public int Quantity
        {
            get => _quantity;
            set => this.RaiseAndSetIfChanged(ref _quantity, value);
        }

        public string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public Ingredient _selectedIngredient = null;
        public Ingredient SelectedIngredient
        {
            get { return _selectedIngredient; }
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedIngredient, value);
            }
        }

        // Add
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> CreateRecipeCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddInstructionCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddTagCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddRecipeIngredientCommand { get; }

        // Remove
        public ReactiveCommand<Instruction, System.Reactive.Unit> RemoveInstructionCommand { get; }
        public ReactiveCommand<Tag, System.Reactive.Unit> RemoveTagCommand { get; }
        public ReactiveCommand<RecipeIngredient, System.Reactive.Unit> RemoveRecipeIngredientCommand { get; }

        public ObservableCollection<Instruction> _instructionsItems;
        public ObservableCollection<Instruction> InstructionsItems
        {
            get => _instructionsItems;
            set => this.RaiseAndSetIfChanged(ref _instructionsItems, value);
        }

        public ObservableCollection<Tag> _tagsItems;
        public ObservableCollection<Tag> TagsItems
        {
            get => _tagsItems;
            set => this.RaiseAndSetIfChanged(ref _tagsItems, value);
        }

        public ObservableCollection<RecipeIngredient> _recipeIngredientsItems;
        public ObservableCollection<RecipeIngredient> RecipeIngredientsItems
        {
            get => _recipeIngredientsItems;
            set => this.RaiseAndSetIfChanged(ref _recipeIngredientsItems, value);
        }


        public CreateRecipeViewModel(RecipeController rc, IngredientController ic, User lu)
        {
            recipeController = rc;
            ingredientController = ic;
            loggedUser = lu;

            AddInstructionCommand = ReactiveCommand.Create(AddInstruction);
            AddTagCommand = ReactiveCommand.Create(AddTag);
            AddRecipeIngredientCommand = ReactiveCommand.Create(AddRecipeIngredient);
            RemoveInstructionCommand = ReactiveCommand.Create<Instruction>(RemoveInstruction);
            RemoveTagCommand = ReactiveCommand.Create<Tag>(RemoveTag);
            RemoveRecipeIngredientCommand = ReactiveCommand.Create<RecipeIngredient>(RemoveRecipeIngredient);

            CreateRecipeCommand = ReactiveCommand.Create(CreateRecipe);
            InstructionsItems = new ObservableCollection<Instruction>();
            TagsItems = new ObservableCollection<Tag>();
            RecipeIngredientsItems = new ObservableCollection<RecipeIngredient>();
        }
        private List<Ingredient> PopulateIngredients()
        {
            List<Ingredient> ingredientsList = ingredientController.GetAllIngredientsDB();
            return ingredientsList;
        }

        public List<Ingredient> Ingredients => PopulateIngredients();

        private void AddInstruction()
        {
            InstructionsItems.Add(new Instruction(Instructions));
            Instructions = "";
        }

        private void RemoveInstruction(Instruction instruction)
        {
            if (InstructionsItems.Count > 0)
            {
                InstructionsItems.Remove(instruction);
            }
        }

        private void AddTag()
        {
            TagsItems.Add(new Tag(Tag));
            Tag = "";
        }

        private void RemoveTag(Tag tag)
        {
            if (TagsItems.Count > 0)
            {
                TagsItems.Remove(tag);
            }
        }

        public void AddRecipeIngredient()
        {
            RecipeIngredient ri = new RecipeIngredient();
            ri.Ingredient = SelectedIngredient;
            SelectedIngredient = null;
            ri.Quantity = Quantity;
            Quantity = 0;
            RecipeIngredientsItems.Add(ri);
        }

        public void RemoveRecipeIngredient(RecipeIngredient recipeIngredient)
        {
            if (RecipeIngredientsItems.Count > 0)
            {
                RecipeIngredientsItems.Remove(recipeIngredient);
            }
        }

        private void CreateRecipe()
        {
            try
            {
                ShowError("");
                recipeController.CreateRecipeDB(RecipeName, (Member)loggedUser, RecipeDescription, PreparationTime, CookingTime, InstructionsItems.ToList(), TagsItems.ToList(), Servings, RecipeIngredientsItems.ToList());
            }
            catch (Exception e)
            {
                ShowError(e.Message);
            }
        }

        public void ShowError(string errorMsg)
        {
            ErrorMessage = errorMsg;
        }

    }
}