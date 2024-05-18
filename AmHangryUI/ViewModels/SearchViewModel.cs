using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Diagnostics.Tracing;

namespace AmHangryUI.ViewModels
{
    public class SearchViewModel : ViewModelBase
    {
        public RecipeController recipeController;
        public IngredientController ingredientController;
        // public List<string> _searchOptions;
        // public List<string> SearchOptions
        // {
        //     get => _searchOptions;
        //     set => this.RaiseAndSetIfChanged(ref _searchOptions, value);
        // }
        public string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public ObservableCollection<string> SearchOptions { get; set; }

        public ObservableCollection<Recipe> _recipesList;
        public ObservableCollection<Recipe> RecipeList
        {
            get => _recipesList;
            set => this.RaiseAndSetIfChanged(ref _recipesList, value);
        }

        public string SelectedOption { get; set; }
        public string Input { get; set; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> SearchCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> RecipeCommand { get; }
        public ObservableCollection<Instruction> _instructionsItems;
        public ObservableCollection<Instruction> InstructionsItems
        {
            get => _instructionsItems;
            set => this.RaiseAndSetIfChanged(ref _instructionsItems, value);
        }

        public SearchViewModel(RecipeController rc, IngredientController ic)
        {
            recipeController = rc;
            ingredientController = ic;
            List<string> options = new List<string> { "By Name", "By Exact Name", "By User", "By Description", "By Time", "By Tag", "By Servings", "By Exact Ingredient", "By Ingredient", "By Ratings" };
            SearchOptions = new ObservableCollection<string>(options);

            SearchCommand = ReactiveCommand.Create(SearchRecipe);
            RecipeList = new ObservableCollection<Recipe>();
        }

        public void SearchRecipe()
        {
            switch (SelectedOption)
            {
                case "By Name":
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByName(Input));
                    break;

                case "By Exact Name":
                    Recipe resultRecipe = recipeController.SearchByExactName(Input);
                    if (resultRecipe != null)
                        RecipeList.Add(resultRecipe);
                    break;

                case "By User":
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByUser(Input));
                    break;

                case "By Description":
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByDescription(Input));
                    break;

                case "By Time":
                    if (int.TryParse(Input, out int time))
                    {
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByTime(time));
                    }
                    break;

                case "By Tag":
                    string[] strTags = Input.Split(' ');
                    List<Tag> tags = new List<Tag>();
                    foreach (string tag in strTags)
                    {
                        tags.Add(new Tag(tag));
                    }
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByTag(tags));
                    break;

                case "By Servings":
                    if (int.TryParse(Input, out int serving))
                    {
                        ShowError("");
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByServings(serving));
                    }

                    break;

                case "By Ingredient":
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
                            //print error to the search view
                            ShowError(e.Message);
                            break;
                        }
                    }
                    if (validIngredients)
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByIngredients(ingredients));
                    break;

                case "By Exact Ingredient":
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
                            //print error to the search view
                            ShowError(e.Message);
                            RecipeList = new ObservableCollection<Recipe>();
                            break;
                        }
                    }
                    if (validIngredientsList)
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByExactIngredients(ingredientsList));
                    break;

                case "By Ratings":
                    if (int.TryParse(Input, out int rate))
                    {
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByRating(rate));
                    }

                    break;
            }
        }

        public void ShowError(string errorMsg)
        {
            ErrorMessage = errorMsg;
        }

    }
}