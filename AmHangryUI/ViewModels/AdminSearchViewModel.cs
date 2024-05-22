using ReactiveUI;
using System.Collections.ObjectModel;

namespace AmHangryUI.ViewModels
{
    public class AdminSearchViewModel : ViewModelBase
    {
        public RecipeController recipeController;
        public IngredientController ingredientController;
        public string _message = string.Empty;
        public string Message
        {
            get => _message;
            set => this.RaiseAndSetIfChanged(ref _message, value);
        }

        private string _selectedOption = null!;
        public string SelectedOption
        {
            get => _selectedOption;
            set => _selectedOption = value;

        }

        private string _selectedSortOption = null!;
        public string SelectedSortOption
        {
            get => _selectedSortOption;
            set => _selectedSortOption = value;
        }

        private string _input = null!;
        public string Input
        {
            get => _input;
            set => _input = value;
        }

        public ObservableCollection<string> SearchOptions { get; set; }
        public ObservableCollection<string> SortOptions { get; set; }
        private ObservableCollection<Recipe> _recipesList = null!;
        public ObservableCollection<Recipe> RecipeList
        {
            get => _recipesList;
            set => this.RaiseAndSetIfChanged(ref _recipesList, value);
        }
        private ObservableCollection<Instruction> _instructionsItems = null!;
        public ObservableCollection<Instruction> InstructionsItems
        {
            get => _instructionsItems;
            set => this.RaiseAndSetIfChanged(ref _instructionsItems, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> SearchCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> SortCommand { get; }

        public AdminSearchViewModel(RecipeController rc, IngredientController ic)
        {
            recipeController = rc;
            ingredientController = ic;
            List<string> options = new List<string> { "ALL", "By Name", "By Exact Name", "By User", "By Description", "By Time", "By Tag", "By Servings", "By Exact Ingredient", "By Ingredient", "By Ratings" };
            SearchOptions = new ObservableCollection<string>(options);

            List<string> sortOptions = new List<string> { "name", "owner", "time", "rating", "serving", "calories", "proteins", "fats", "carbs", "cost" };
            SortOptions = new ObservableCollection<string>(sortOptions);

            SearchCommand = ReactiveCommand.Create(SearchRecipe);
            SortCommand = ReactiveCommand.Create(SortBy);
            RecipeList = new ObservableCollection<Recipe>();

            SelectedOption = "ALL";
            SearchRecipe();
        }

        public void SearchRecipe()
        {
            switch (SelectedOption)
            {
                case "ALL":
                    ShowMessage("");
                    RecipeList = new ObservableCollection<Recipe>(recipeController.getAllRecipesDB());
                    break;
                case "By Name":
                    ShowMessage("");
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByName(Input));
                    break;

                case "By Exact Name":
                    ShowMessage("");
                    if (Input is not null)
                    {
                        Recipe? resultRecipe = recipeController.SearchByExactName(Input);
                        if (resultRecipe != null)
                        {
                            List<Recipe> recipe = new List<Recipe> { resultRecipe };
                            RecipeList = new ObservableCollection<Recipe>(recipe);
                        }
                        else
                        {
                            RecipeList = new ObservableCollection<Recipe>();
                        }
                    }
                    break;

                case "By User":
                    ShowMessage("");
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByUser(Input));
                    break;

                case "By Description":
                    ShowMessage("");
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByDescription(Input));
                    break;

                case "By Time":
                    ShowMessage("");
                    if (int.TryParse(Input, out int time))
                    {
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByTime(time));
                    }
                    break;

                case "By Tag":
                    ShowMessage("");
                    string[] strTags = Input.Split(' ');
                    List<Tag> tags = new List<Tag>();
                    foreach (string tag in strTags)
                    {
                        tags.Add(new Tag(tag));
                    }
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByTag(tags));
                    break;

                case "By Servings":
                    ShowMessage("");
                    if (int.TryParse(Input, out int serving))
                    {
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByServings(serving));
                    }
                    else
                    {
                        ShowMessage("Enter a valid number for Servings");
                    }

                    break;

                case "By Ingredient":
                    ShowMessage("");
                    string[] strIngredients = Input.Split(' ');
                    bool validIngredients = true;
                    List<string> ingredients = new List<string>();

                    foreach (string ingredient in strIngredients)
                    {
                        try
                        {
                            Ingredient i = ingredientController.SearchByExactName(ingredient);
                            ingredients.Add(ingredient);
                        }
                        catch (Exception e)
                        {
                            validIngredients = false;
                            ShowMessage(e.Message);
                            break;
                        }
                    }
                    if (validIngredients)
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByIngredients(ingredients));
                    break;

                case "By Exact Ingredient":
                    ShowMessage("");
                    string[] ingredientsArray = Input.Split(' ');
                    bool validIngredientsList = true;
                    List<string> ingredientsList = new List<string>();

                    foreach (string ingredient in ingredientsArray)
                    {
                        try
                        {
                            Ingredient i = ingredientController.SearchByExactName(ingredient);
                            ingredientsList.Add(ingredient);
                        }
                        catch (Exception e)
                        {
                            validIngredientsList = false;
                            ShowMessage(e.Message);
                            RecipeList = new ObservableCollection<Recipe>();
                            break;
                        }
                    }
                    if (validIngredientsList)
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByExactIngredients(ingredientsList));
                    break;

                case "By Ratings":
                    ShowMessage("");
                    if (int.TryParse(Input, out int rate))
                    {
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByRating(rate));
                    }
                    break;
            }
        }

        public void SortBy()
        {
            if (RecipeList != null && RecipeList.Count > 0 && SelectedSortOption != null)
                RecipeList = new ObservableCollection<Recipe>(recipeController.SortByCriteria(RecipeList.ToList(), SelectedSortOption));
        }

        public void ShowMessage(string msg)
        {
            Message = msg;
        }
    }
}