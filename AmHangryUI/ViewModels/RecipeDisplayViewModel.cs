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

        public Recipe Recipe { get; set; }
        public MemberController MemberController { get; set; }

        public Member? loggedUser;

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> AddToFavoriteCommand { get; }
        public RecipeDisplayViewModel(Recipe recipe, MemberController mc, Member user)
        {
            Recipe = recipe;
            MemberController = mc;
            loggedUser=user;
            AddToFavoriteCommand = ReactiveCommand.Create(AddFavorite);
        }

        public void AddFavorite()
        {
            try
            {
                MemberController.AddFavRecipe(Recipe,loggedUser);
            }
            catch (Exception e)
            {

            }
        }
    }
}