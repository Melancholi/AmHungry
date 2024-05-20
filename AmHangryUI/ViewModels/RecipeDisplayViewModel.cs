using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;

namespace AmHangryUI.ViewModels
{
    public class RecipeDisplayViewModel : ViewModelBase
    {

        private Recipe _recipe;

        public Recipe Recipe
        {
            get => _recipe;
            set => this.RaiseAndSetIfChanged(ref _recipe, value);
        }
        public MemberController MemberController { get; set; }

        public Member? loggedUser;

        public string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddToFavoriteCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> UnitConversionCommand { get; }
        public RecipeDisplayViewModel(Recipe recipe, MemberController mc, Member user)
        {
            Recipe = recipe;
            MemberController = mc;
            loggedUser = user;
            AddToFavoriteCommand = ReactiveCommand.Create(AddFavorite);
            UnitConversionCommand = ReactiveCommand.Create(ConvertIngredients);
        }

        public void AddFavorite()
        {
            try
            {
                ShowError("");
                MemberController.AddFavRecipe(Recipe, loggedUser);
            }
            catch (Exception e)
            {
                ShowError(e.Message);
            }
        }

        public void ConvertIngredients()
        {
            // if (Recipe != null)
            // {
            //     foreach (var recipeIngredient in Recipe.RecipeIngredients)
            //     {
            //         recipeIngredient.Ingredient.Amount = recipeIngredient.Ingredient.UnitConversion();
            //     }
            // }
        }

        public void ShowError(string errorMsg)
        {
            ErrorMessage = errorMsg;
        }
    }
}