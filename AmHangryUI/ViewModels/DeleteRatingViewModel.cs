
using ReactiveUI;
using UserNameSpace;


namespace AmHangryUI.ViewModels
{
    public class DeleteRatingViewModel : ViewModelBase
    {
        public RecipeController RecipeController { get; set; }
        public Recipe Recipe{get;set;}
        public Member UserLogged { get; set; }
        public string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Confirm { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Delete { get; }
        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Cancel { get; }

        public DeleteRatingViewModel(Recipe recipe)
        {
            Recipe = recipe;

            Confirm = ReactiveCommand.Create(()=>{});
            Cancel = ReactiveCommand.Create(()=>{});
        }

        public bool DeleteRating()
        {
            try
            {
                Recipe.ClearRatingList();
                return true;
            }
            catch (Exception e)
            {
                ShowErrorMessage(e.Message);
                return false;
            }
        }
        public void ShowErrorMessage(string errorMsg)
        {
            ErrorMessage = errorMsg;
        }

    }
}