using ReactiveUI;
using UserNameSpace;
using System.Windows.Input;
using System.Reactive;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia;
using System.Collections.Generic;
using System;
using System.Collections.ObjectModel;

namespace AmHangryUI.ViewModels
{
    public class FavouriteRecipeViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private Member _loggedUser;
        private string _memberData;
        private string _userName;
        private string _profilePicture;
        private string _userDescription;

        public string NewValue;

        private ObservableCollection<Recipe> _favoriteRecipe;
        private ViewModelBase _contentViewModel;

        public FavouriteRecipeViewModel(MemberController memberControler, Member currentUser)
        {
            LoggedUser = currentUser;
            MemberController = memberControler;
            FavoriteRecipe = new ObservableCollection<Recipe>(MemberController.);   
        }

        public ObservableCollection<Recipe> FavoriteRecipe
        {
            get
            {
                return _favoriteRecipe;
            }
            set
            {
                _favoriteRecipe = value;
            }
        }   


        public ViewModelBase ContentViewModel
        {
            get => _contentViewModel;
            set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
        }



        public Member LoggedUser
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
