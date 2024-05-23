using ReactiveUI;
using UserNameSpace;
using System.IO;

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
using AvaloniaMiaDev.Helpers;

namespace AmHangryUI.ViewModels
{
    public class ProfileViewModel : ViewModelBase
    {
        private MemberController _memberController = null!;
        private User _selectedUser = null!;
        private string _memberData = string.Empty;
        private string _userName = string.Empty;
        private string _profilePicture = string.Empty;
        private string _userDescription = string.Empty;

        public string NewValue = string.Empty;

        private string _myRecipes = string.Empty;
        private ViewModelBase _contentViewModel = null!;

        private Bitmap _bitmapProfilePic =null!;

        public Bitmap BitmapProfilePic
        {
            get => _bitmapProfilePic;
            set => this.RaiseAndSetIfChanged(ref _bitmapProfilePic, value);
        }

        public ProfileViewModel(MemberController memberControler, User currentUser)
        {
            SelectedUser = currentUser;
            MemberController = memberControler;
            UserName = SelectedUser.Username;
            ProfilePicture = ((Member)SelectedUser).ProfilePicture;
            UserDescription = ((Member)SelectedUser).UserDescription;
            MemberData = SelectedUser.ToString();
            MyRecipes = ((Member)SelectedUser).ListOwnedRecipe();
            BitmapProfilePic = ImageHelper.LoadFromResource(ProfilePicture);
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



        public User SelectedUser
        {
            get
            {
                return _selectedUser;
            }
            set
            {
                _selectedUser = value;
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
            MemberController.DeleteMyAccount((Member)_selectedUser);

        }





    }
}
