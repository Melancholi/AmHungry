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
        public Member? _loggedUser;
        public Member LoggedUser
        {
            get => _loggedUser;
            set => _loggedUser =value;
        }
        public Recipe Recipe{get;set;}
        public MemberController MemberController { get; set; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }
        public DeleteRecipeViewModel(Recipe recipeToDelete,MemberController mc, Member user)
        {
            MemberController = mc;
            LoggedUser=user;
            Recipe =recipeToDelete;

            Confirm = ReactiveCommand.Create(() => {});
            Cancel = ReactiveCommand.Create(() => {});
        }
        
        public void DeleteRecipe(Recipe recipe){
           MemberController.DeleteOwnedRecipe(recipe,LoggedUser);
           LoggedUser.OwnedRecipes.Remove(recipe);
        }
    }
}