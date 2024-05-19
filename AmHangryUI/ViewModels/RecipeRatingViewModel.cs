using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Diagnostics.Tracing;
using System.Security.Cryptography.X509Certificates;


namespace AmHangryUI.ViewModels
{
    public class RecipeRatingViewModel : ViewModelBase
    {
        public RecipeController RecipeController { get; set; }

        private Recipe _recipe = null;
        public Recipe Recipe
        {
            get => _recipe;
            set => this.RaiseAndSetIfChanged(ref _recipe, value);
        }

        private double _userRating;

        public double UserRating
        {
            get => _userRating;
            set => this.RaiseAndSetIfChanged(ref _userRating, value);
        }

        public Member UserLogged { get; set; }
        public string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }


        public RecipeRatingViewModel(RecipeController rc, Member userLogged, Recipe recipe)
        {
            RecipeController = rc;
            UserLogged = userLogged;
            Recipe = recipe;

            Confirm = ReactiveCommand.Create(ExecuteConfirm);
            Cancel = ReactiveCommand.Create(ExecuteCancel);

            List<Rate> ratings = Recipe.Rates;
            foreach (Rate rate in ratings)
            {
                if (rate.RatedBy.Equals(userLogged.Username))
                {
                    UserRating = rate.Value;
                    break;
                }
            }

        }

        private void ExecuteConfirm()
        {
            // if (UpdateIngredient())
            // {
            //     Message = "Ingredient updated successfully!";
            // }

        }

        private void ExecuteCancel()
        {
            // Logic for cancel operation, if needed
        }

        public bool AddRating()
        {
            try
            {
                RecipeController.RateRecipeDB(UserLogged.Username, 4, Recipe);
                return true;
            }
            catch (Exception e)
            {

                ShowErrorMessage(e.Message);
                return false;
            }
        }

        public void ShowErrorMessage(string errorMsg)
        {
            ErrorMessage = errorMsg;
        }


    }
}