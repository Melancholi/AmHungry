using ReactiveUI;
using UserNameSpace;
using System.Windows.Input;
using System.Reactive;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia;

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
        private bool _isEditDialogOpen;
        public string NewValue { get; set; }

        private ViewModelBase _contentViewModel;

        public ProfileViewModel(MemberController memberControler, User currentUser)
        {
            LoggedUser = currentUser;
            MemberController = memberControler;
            UserName = LoggedUser.Username;
            ProfilePicture = ((Member)LoggedUser).ProfilePicture;
            UserDescription = ((Member)LoggedUser).UserDescription;
            MemberData = LoggedUser.ToString();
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


}
}
