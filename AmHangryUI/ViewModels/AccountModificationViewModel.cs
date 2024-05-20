using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Diagnostics.Tracing;

namespace AmHangryUI.ViewModels
{
    public class AccountModificationViewModel : ViewModelBase
    {
        private MemberController _memberController ;

        public MemberController MemberController
        {
            get => _memberController;
            set => this.RaiseAndSetIfChanged(ref _memberController, value);
        }   

        private ObservableCollection<Member> _members;   

        public ObservableCollection<Member> Members
        {
            get => _members;
            set => this.RaiseAndSetIfChanged(ref _members, value);
        }

        public string _userName;

        public string UserName
        {
            get => _userName;
            set => this.RaiseAndSetIfChanged(ref _userName, value);
        }

        public string _password;

        public string Password
        {
            get => _password;
            set => this.RaiseAndSetIfChanged(ref _password, value);
        }

        private string _userDescription;

        public string UserDescription
        {
            get => _userDescription;
            set => this.RaiseAndSetIfChanged(ref _userDescription, value);
        }

        public AccountModificationViewModel(MemberController memberController)
        {
            _memberController = memberController;
            Members = new ObservableCollection<Member>(MemberController.GetAllMembersDB()); 
        }
        
    }
}