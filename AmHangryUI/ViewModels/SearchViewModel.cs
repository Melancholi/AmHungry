using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;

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
        public ObservableCollection<Recipe> RecipeList { get; set; }
        public string SelectedOption { get; set; }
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
            List<Recipe> list = recipeController.SearchByName("ava");
            RecipeList = new ObservableCollection<Recipe>(list);

            SearchCommand = ReactiveCommand.Create(SearchRecipe);
        }

        public void SearchRecipe()
        {
            
        }

    }
}