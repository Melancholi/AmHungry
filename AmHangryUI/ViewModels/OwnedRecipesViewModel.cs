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
        public User? _loggedUser;
        public User LoggedUser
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
        public UserController UserController { get; set; }
        public RecipeController RecipeController {get; set;}
        public ObservableCollection<Recipe> OwnedRecipes { get; set; }
        public OwnedRecipesViewModel(UserController uc, User user, RecipeController rc)
        {
            UserController = uc;
            LoggedUser = user;
            RecipeController = rc;
            if(LoggedUser is Member)
            {
                MemberController mc = (MemberController) UserController;
                Member member = (Member) LoggedUser;
                if (member.OwnedRecipes != null){
                    OwnedRecipes = new ObservableCollection<Recipe>(mc.GetOwnedRecipes((Member)user));
                }else{
                    OwnedRecipes = new ObservableCollection<Recipe>();
                }
            }
            else
            {
                OwnedRecipes = new ObservableCollection<Recipe>(rc.getAllRecipesDB());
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