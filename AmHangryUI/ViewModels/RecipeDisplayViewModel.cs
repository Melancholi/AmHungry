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
        public UserController userController { get; set; }
        public User? loggedUser;
        private Recipe _recipe;
        public Recipe Recipe
        {
            get => _recipe;
            set => this.RaiseAndSetIfChanged(ref _recipe, value);
        }

        public string _message = string.Empty;
        public string Message
        {
            get => _message;
            set => this.RaiseAndSetIfChanged(ref _message, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddToFavoriteCommand { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> UnitConversionCommand { get; }
        public RecipeDisplayViewModel(Recipe recipe, UserController uc, User user)
        {
            Recipe = recipe;
            userController = uc;
            loggedUser = user;

            AddToFavoriteCommand = ReactiveCommand.Create(AddFavorite);
            UnitConversionCommand = ReactiveCommand.Create(ConvertIngredients);
        }

        public bool DecideVisiblityRating(){
            if (Recipe.Owner.Username == loggedUser.Username){
                return false;
            }else{
                return true;
            }
        }
        public bool RatingFeatureVisibility => DecideVisiblityRating();
        public void AddFavorite()
        {
            try
            {
                MemberController mc = (MemberController) userController;
                mc.AddFavRecipe(Recipe, (Member)loggedUser);
                ShowMessage("You have successfully added the recipe to your favorite list!");
            }
            catch (Exception e)
            {
                ShowMessage(e.Message);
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

        public void ShowMessage(string msg)
        {
            Message = msg;
        }
    }
}