using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Reactive.Linq;
using DynamicData;

namespace AmHangryUI.ViewModels
{
    public class DeleteRecipeViewModel : ViewModelBase
    {
        public User? _loggedUser = null!;
        public User LoggedUser
        {
            get => _loggedUser;
            set => _loggedUser =value;
        }
        public Recipe Recipe{get;set;}
        public MemberController MemberController { get; set; }
        public RecipeController RecipeController { get; set; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }
        public DeleteRecipeViewModel(Recipe recipeToDelete,MemberController mc, User user, RecipeController rc)
        {
            MemberController = mc;
            LoggedUser = user;
            Recipe = recipeToDelete;
            RecipeController = rc;

            Confirm = ReactiveCommand.Create(() => {});
            Cancel = ReactiveCommand.Create(() => {});
        }
        
        public void DeleteRecipe(Recipe recipe){
            if(LoggedUser is Member)
            {
                Member member = (Member) LoggedUser;
                MemberController.DeleteOwnedRecipe(recipe,member);
                member.OwnedRecipes.Remove(recipe);
            }
            else
            {
                RecipeController.DeleteRecipeDB(Recipe);
            }
        }
    }
}