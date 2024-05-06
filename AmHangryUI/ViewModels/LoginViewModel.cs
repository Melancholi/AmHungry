using UserNameSpace;
using ReactiveUI;
using System.Reactive;

namespace AmHangryUI.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly MemberController _memberController;

        public string Username { get; set; }
        public string Password { get; set; }

        public Member? Member { get; set; }

        public ReactiveCommand<Unit, Unit> Register { get; }
        public ReactiveCommand<Unit, Unit> Login { get; }

        public LoginViewModel(MemberController memberController)
        {
            _memberController = memberController;
            //Register = ReactiveCommand.Create(() => _memberController.CreateMember(Username, Password));
            Register = ReactiveCommand.Create(() =>
            {
                _memberController.CreateMember(Username, Password);
                Member = _memberController.GetMember(Username);
                return Member;
            });

            Login = ReactiveCommand.Create(() =>
            {
                bool validate = _memberController.VerifyLogin(Username, Password);
                if (validate)
                {
                    Member = _memberController.GetMember(Username);
                    return Member;
                }
            });
        }
    }
}
