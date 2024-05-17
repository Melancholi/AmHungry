using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;
using System;

namespace AmHangryUI.ViewModels
{
    public class ProfileViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private User _loggedUser;
        private string _memberData;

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
        public ProfileViewModel(MemberController memberControler, User currentUser)
        {
            LoggedUser = currentUser;
            MemberController = memberControler;
            MemberData = currentUser.ToString();
        }


    }
}
