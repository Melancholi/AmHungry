using ReactiveUI;
using UserNameSpace;
using System.Windows.Input;
using System.Reactive;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia;
using System.Collections.Generic;
using System;
using System.Collections.ObjectModel;

namespace AmHangryUI.ViewModels
{
    public class FavoriteRecipeViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private User _loggedUser;
        public string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }
        public string NewValue;

        private ObservableCollection<Recipe> _myFavRecipes;
        private ViewModelBase _contentViewModel;

        private RecipeController _recipeController;

        private IngredientController _ingredientController;



        public FavoriteRecipeViewModel(MemberController memberController, User currentUser, RecipeController recipeController, IngredientController ingredientController)
        {
            LoggedUser = currentUser;
            MemberController = memberController;
            this.recipeController = recipeController;
            List<string> options = new List<string> { "ALL", "By Name", "By Exact Name", "By User", "By Description", "By Time", "By Tag", "By Servings", "By Exact Ingredient", "By Ingredient", "By Ratings" };
            SearchOptions = new ObservableCollection<string>(options);

            SearchCommand = ReactiveCommand.Create(SearchRecipe);
            RecipeList = new ObservableCollection<Recipe>();

            SelectedOption = "ALL";
            SearchRecipe();
        }

        public IngredientController ingredientController
        {
            get => _ingredientController;
            set => this.RaiseAndSetIfChanged(ref _ingredientController, value);
        }
        public ObservableCollection<Recipe> MyFavRecipe
        {
            get => _myFavRecipes;
            set => this.RaiseAndSetIfChanged(ref _myFavRecipes, value);
        }
        public ViewModelBase ContentViewModel
        {
            get => _contentViewModel;
            set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
        }

        public RecipeController recipeController
        {
            get => _recipeController;
            set => this.RaiseAndSetIfChanged(ref _recipeController, value);
        }


        public User LoggedUser
        {
            get
            {
                return _loggedUser;
            }
            set
            {
                _loggedUser = value;
            }
        }
        public MemberController MemberController
        {
            get
            {
                return _memberController;
            }
            set
            {
                _memberController = value;
            }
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

        public void SearchRecipe()
        {
            switch (SelectedOption)
            {
                case "ALL":

                    try
                    {
                        ShowError("");
                        RecipeList = new ObservableCollection<Recipe>(MyFavRecipe);
                        break; 
                    }
                    catch (ArgumentNullException )
                    {
                        ShowError("No recipes found for you");
                        break;
                    }
                    catch (Exception )
                    {
                        ShowError("No recipes found for you");
                        break;
                    }
                case "By Name":
                    ShowError("");
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByName(Input));
                    break;

                case "By Exact Name":
                    ShowError("");
                    Recipe resultRecipe = recipeController.SearchByExactName(Input);

                    if (resultRecipe != null)
                    {
                        List<Recipe> recipe = new List<Recipe> { resultRecipe };
                        RecipeList = new ObservableCollection<Recipe>(recipe);
                    }
                    else
                    {
                        RecipeList = new ObservableCollection<Recipe>();
                    }
                    break;

                case "By User":
                    ShowError("");
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByUser(Input));
                    break;

                case "By Description":
                    ShowError("");
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByDescription(Input));
                    break;

                case "By Time":
                    ShowError("");
                    if (int.TryParse(Input, out int time))
                    {
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByTime(time));
                    }
                    break;

                case "By Tag":
                    ShowError("");
                    string[] strTags = Input.Split(' ');
                    List<Tag> tags = new List<Tag>();
                    foreach (string tag in strTags)
                    {
                        tags.Add(new Tag(tag));
                    }
                    RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByTag(tags));
                    break;

                case "By Servings":
                    ShowError("");
                    if (int.TryParse(Input, out int serving))
                    {
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByServings(serving));
                    }
                    else
                    {
                        ShowError("Enter a valid number for Servings");
                    }

                    break;

                case "By Ingredient":
                    ShowError("");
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
                    ShowError("");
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
                    ShowError("");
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
