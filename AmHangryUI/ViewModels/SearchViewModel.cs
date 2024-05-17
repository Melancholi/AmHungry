using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;

namespace AmHangryUI.ViewModels
{
    public class SearchViewModel : ViewModelBase
    {
        public RecipeController recipeController;

        public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> CreateRecipeCommand { get; }

        public ObservableCollection<Instruction> _instructionsItems;
        public ObservableCollection<Instruction> InstructionsItems
        {
            get => _instructionsItems;
            set => this.RaiseAndSetIfChanged(ref _instructionsItems, value);
        }

        public SearchViewModel(RecipeController rc)
        {
            recipeController = rc;
       
        }
      
    }
}