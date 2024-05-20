using ReactiveUI;
using UserNameSpace;
using System.Windows.Input;
using System.Reactive;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia;
using System.Collections.Generic;
using System;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Markup.Xaml;

namespace AmHangryUI.ViewModels
{
    public class ProfileViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private User _loggedUser;
        private string _memberData;
        private string _userName;
        private string _profilePicture;
        private string _userDescription;

        public string NewValue;

        private string _myRecipes;
        private ViewModelBase _contentViewModel;

        public ProfileViewModel(MemberController memberControler, User currentUser)
        {
            LoggedUser = currentUser;
            MemberController = memberControler;
            UserName = LoggedUser.Username;
            ProfilePicture = ((Member)LoggedUser).ProfilePicture;
            UserDescription = ((Member)LoggedUser).UserDescription;
            MemberData = LoggedUser.ToString();
            MyRecipes = ((Member)LoggedUser).ListOwnedRecipe();
        }

        public string MyRecipes
        {
            get => _myRecipes;
            set => this.RaiseAndSetIfChanged(ref _myRecipes, value);
        }

        public ViewModelBase ContentViewModel
        {
            get => _contentViewModel;
            set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
        }

        public string UserDescription
        {
            get => _userDescription;
            set => this.RaiseAndSetIfChanged(ref _userDescription, value);
        }

        public string ProfilePicture
        {
            get => _profilePicture;
            set => this.RaiseAndSetIfChanged(ref _profilePicture, value);
        }
        public string UserName
        {
            get => _userName;
            set => this.RaiseAndSetIfChanged(ref _userName, value);
        }
        public string MemberData
        {
            get => _memberData;
            set => this.RaiseAndSetIfChanged(ref _memberData, value);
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

        public void DeleteMyAccount()
        {
            MemberController.DeleteMyAccount((Member)LoggedUser);
             
        }
        public void NewImage()
        {
            MemberController.RemoveProfilePicture((Member)LoggedUser);
            ProfilePicture = NewValue;
        }   
      
        


    }
}
