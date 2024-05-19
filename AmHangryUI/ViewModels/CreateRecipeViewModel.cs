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

        public Ingredient _selectedIngredient;
        public Ingredient SelectedIngredient
        {
            get { return _selectedIngredient; }
            set
            {
                this.RaiseAndSetIfChanged(ref _selectedIngredient, value);
                
            }
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> CreateRecipeCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddInstructionCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddTagCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddRecipeIngredientCommand { get; }

        // Remove
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveInstructionCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveTagCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RemoveRecipeIngredientCommand { get; }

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

            RemoveInstructionCommand = ReactiveCommand.Create(RemoveInstruction);
            RemoveTagCommand = ReactiveCommand.Create(RemoveTag);
            RemoveRecipeIngredientCommand = ReactiveCommand.Create(RemoveRecipeIngredient);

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

        private void RemoveInstruction()
        {
            if (InstructionsItems.Count > 0)
            {
                InstructionsItems.RemoveAt(InstructionsItems.Count - 1);
            }
        }

        private void AddTag()
        {
            TagsItems.Add(new Tag(Tag));
            Tag = "";
        }

        private void RemoveTag()
        {
            if (TagsItems.Count > 0)
            {
                TagsItems.RemoveAt(TagsItems.Count - 1);
            }
        }

        public void AddRecipeIngredient()
        {
            RecipeIngredient ri = new RecipeIngredient();
            ri.Ingredient = SelectedIngredient;
            SelectedIngredient = null;
            ri.Quantity = Quantity;
            Quantity=0;
            RecipeIngredientsItems.Add(ri);
        }

        public void RemoveRecipeIngredient()
        {
            if (RecipeIngredientsItems.Count > 0)
            {
                RecipeIngredientsItems.RemoveAt(RecipeIngredientsItems.Count  - 1);
            }   
        }

        private void CreateRecipe()
        {
            recipeController.CreateRecipeDB(RecipeName, (Member)loggedUser, RecipeDescription, PreparationTime, CookingTime, InstructionsItems.ToList(), TagsItems.ToList(), Servings, RecipeIngredientsItems.ToList());
        }

    }
}