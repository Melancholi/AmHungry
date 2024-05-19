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
        private ViewModelBase _contentViewModel;
        public ViewModelBase ContentViewModel
        {
            get => _contentViewModel;
            private set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
        }
        public Member? loggedUser;
        public MemberController MemberController { get; set; }
        public ObservableCollection<Recipe> OwnedRecipes { get; set; }

        public ReactiveCommand<Recipe, System.Reactive.Unit> DetailsCommand { get; }
        public ReactiveCommand<Recipe, System.Reactive.Unit> UpdateCommand { get; }
        public ReactiveCommand<Recipe, System.Reactive.Unit> DeleteCommand { get; }
        public OwnedRecipesDisplayViewModel(MemberController mc, Member user)
        {
            MemberController = mc;
            loggedUser=user;
            if (loggedUser.OwnedRecipes !=null){
                OwnedRecipes = new ObservableCollection<Recipe>(loggedUser.OwnedRecipes);
            }else{
                OwnedRecipes = new ObservableCollection<Recipe>();
            }

            DetailsCommand = ReactiveCommand.Create<Recipe>(ShowDetails);
            UpdateCommand = ReactiveCommand.Create<Recipe>(UpdateRecipe);
            DeleteCommand = ReactiveCommand.Create<Recipe>(DeleteRecipe);
        }
        
        //I'll base the code off the recipe display
        public void ShowDetails(Recipe recipe){
            
        }
        public void UpdateRecipe(Recipe recipe){
            
        }
        public void DeleteRecipe(Recipe recipe){
           MemberController.DeleteOwnedRecipe(recipe,loggedUser);
           OwnedRecipes.Remove(recipe);
        }
    }
}