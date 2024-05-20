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
    public class OwnedRecipesViewModel : ViewModelBase
    {
        public Member? _loggedUser;
        public Member LoggedUser
        {
            get => _loggedUser;
            set => _loggedUser =value;
        }
        private string _message;
        public string Message
        {
            get=> _message;
            set=> this.RaiseAndSetIfChanged(ref _message, value);
        }
        public MemberController MemberController { get; set; }
        public RecipeController RecipeController {get; set;}
        public ObservableCollection<Recipe> OwnedRecipes { get; set; }
        public OwnedRecipesViewModel(MemberController mc, Member user)
        {
            MemberController = mc;
            LoggedUser= user;
            if (LoggedUser.OwnedRecipes !=null){
                OwnedRecipes = new ObservableCollection<Recipe>(mc.GetOwnedRecipes(user));
            }else{
                OwnedRecipes = new ObservableCollection<Recipe>();
            }
        }
        public void SuccessDeleteMessage(){
            Message = "Recipe deleted successfuly!";
        }
        public void SuccessUpdateMessage(){
            Message = "Recipe updated successfuly!";
        }
    }
}