using Avalonia.Media.Imaging;
using Avalonia.Platform;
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

        private string _profilePicture;

        public string ProfilePicture
        {
            get => _profilePicture;
            set => this.RaiseAndSetIfChanged(ref _profilePicture, value);
        }

        public static Bitmap LoadFromResource(Uri resourceUri)
        {
            return new Bitmap(AssetLoader.Open(resourceUri));
        }


        public ReactiveCommand<string, System.Reactive.Unit> UpdateProfilePictureCommand { get; }


        public ProfilePictureViewModel(MemberController memberController, User loggedUser)
        {
            _memberController = memberController;
            _loggedUser = loggedUser;
            var profilePicturePath = ((Member)loggedUser).ProfilePicture;
            UpdateProfilePictureCommand = ReactiveCommand.Create<string>(UpdateProfilePicture);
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

        public void UpdateProfilePicture(string picture)
        {
            try
            {
                MemberController.UpdateProfilePicture(picture, (Member)LoggedUser);
                ProfilePicture = picture;
                Message = "Profile Picture Updated";
            }
            catch (Exception e)
            {
                Message = e.Message;
            }
        }
    }
}