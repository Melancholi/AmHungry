using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ReactiveUI;
using UserNameSpace;

namespace AmHangryUI.ViewModels
{
    public class ProfilePictureViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private User _loggedUser;

        private string _message;

        public string Message
        {
            get => _message;
            set => this.RaiseAndSetIfChanged(ref _message, value);
        }

        private string _username;
        public string Username
        {
            get => _username;
            set => this.RaiseAndSetIfChanged(ref _username, value);
        }
        public List<string> ProfilePictureNames { get; set; }


        private string description;
        public string Description
        {
            get => description;
            set => this.RaiseAndSetIfChanged(ref description, value);
        }
        public ProfilePictureViewModel(MemberController memberController, User loggedUser)
        {
            _memberController = memberController;
            _loggedUser = loggedUser;

            var assetsPath = Path.Combine(Directory.GetCurrentDirectory(), "Assets/profilepics/");
            ProfilePictureNames = Directory.GetFiles(assetsPath, "*")
                                           .Select(Path.GetFileName)
                                           .ToList();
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


