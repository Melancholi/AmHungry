using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ReactiveUI;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class FavoriteRecipeViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private User _loggedUser;
        private List<Recipe> _favoriteRecipes;
        public List<Recipe> FavoriteRecipes
        {
            get => _favoriteRecipes;
            set => this.RaiseAndSetIfChanged(ref _favoriteRecipes, value);
        }

        public FavoriteRecipeViewModel(MemberController memberController, User loggedUser)
        {
            _memberController = memberController;
            _loggedUser = loggedUser;

        }
        public User LoggedUser
        {
            get
            {
                return _loggedUser;
            }
            set
            {
                _loggedUser = value;
            }
        }

        public MemberController MemberController
        {
            get
            {
                return _memberController;
            }
            set
            {
                _memberController = value;
            }
        }

    }
}


