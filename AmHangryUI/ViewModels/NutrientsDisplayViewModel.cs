using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;

namespace AmHangryUI.ViewModels
{
    public class NutrientsDisplayViewModel : ViewModelBase
    {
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

          public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }
        public NutrientsDisplayViewModel(Recipe recipe)
        {
            Recipe = recipe;

            Confirm = ReactiveCommand.Create(()=>{});
            Cancel = ReactiveCommand.Create(()=>{});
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