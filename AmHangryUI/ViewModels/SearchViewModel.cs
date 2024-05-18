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
        // public List<string> _searchOptions;
        // public List<string> SearchOptions
        // {
        //     get => _searchOptions;
        //     set => this.RaiseAndSetIfChanged(ref _searchOptions, value);
        // }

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

        public SearchViewModel(RecipeController rc)
        {
            recipeController = rc;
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

                // case "By Tag":
                //     List<Tag> tags = new List<Tag>{new Tag(Input)};
                //     RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByTag(tags));
                //     break;

                case "By Servings":
                    if (int.TryParse(Input, out int serving))
                    {
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByServings(serving));
                    }

                    break;

                // case "By Ingredient":
                //     RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByName(Input));
                //     break;

                // case "By Exact Ingredient":
                //     RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByName(Input));
                //     break;

                case "By Ratings":
                    if (int.TryParse(Input, out int rate)){
                        RecipeList = new ObservableCollection<Recipe>(recipeController.SearchByRating(rate));
                    }
                    
                    break;
            }
        }

    }
}