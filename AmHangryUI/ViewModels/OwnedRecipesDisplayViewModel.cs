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
    public class OwnedRecipesDisplayViewModel : ViewModelBase
    {
        public Member? _loggedUser;
        public Member LoggedUser
        {
            get => _loggedUser;
            set => _loggedUser =value;
        }
        public MemberController MemberController { get; set; }
        public ObservableCollection<Recipe> OwnedRecipes { get; set; }
        public ReactiveCommand<Recipe, System.Reactive.Unit> DeleteCommand { get; }
        public OwnedRecipesDisplayViewModel(MemberController mc, Member user)
        {
            MemberController = mc;
            LoggedUser=user;
            if (LoggedUser.OwnedRecipes !=null){
                OwnedRecipes = new ObservableCollection<Recipe>(LoggedUser.OwnedRecipes);
            }else{
                OwnedRecipes = new ObservableCollection<Recipe>();
            }
            DeleteCommand = ReactiveCommand.Create<Recipe>(DeleteRecipe);
        }
        
        public void DeleteRecipe(Recipe recipe){
           MemberController.DeleteOwnedRecipe(recipe,LoggedUser);
           OwnedRecipes.Remove(recipe);
        }
    }
}