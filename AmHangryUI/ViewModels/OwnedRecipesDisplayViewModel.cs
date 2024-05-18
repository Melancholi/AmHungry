using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Reactive.Linq;

namespace AmHangryUI.ViewModels
{
    public class OwnedRecipesDisplayViewModel : ViewModelBase
    {

        public MemberController MemberController { get; set; }

        public Member? loggedUser;

        public ObservableCollection<Recipe> OwnedRecipes { get; set; }
        public OwnedRecipesDisplayViewModel(MemberController mc, Member user)
        {
            MemberController = mc;
            loggedUser=user;
            if (loggedUser.OwnedRecipes !=null){
                OwnedRecipes = new ObservableCollection<Recipe>(loggedUser.OwnedRecipes);
            }else{
                OwnedRecipes = new ObservableCollection<Recipe>();
            }
        }

    }
}