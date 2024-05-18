using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;

namespace AmHangryUI.ViewModels
{
    public class OwnedRecipesDisplayViewModel : ViewModelBase
    {

        public Recipe Recipe { get; set; }
        public MemberController MemberController { get; set; }

        public Member? loggedUser;

        public ObservableCollection<Recipe> Recipes { get; set; }
        public OwnedRecipesDisplayViewModel(Recipe recipe, MemberController mc, Member user)
        {
            Recipe = recipe;
            MemberController = mc;
            loggedUser=user;
        }
    }
}