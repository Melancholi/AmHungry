using System.Collections.Generic;
using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using System.Linq;

namespace AmHangryUI.ViewModels
{
    public class RecipeDisplayViewModel : ViewModelBase
    {

        public Recipe Recipe { get; set; }

        public RecipeDisplayViewModel(Recipe recipe)
        {
            Recipe = recipe;
        }
    }
}