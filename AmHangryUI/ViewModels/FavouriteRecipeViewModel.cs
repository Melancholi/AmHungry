using ReactiveUI;
using UserNameSpace;
using System.Collections.ObjectModel;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AmHangryUI.ViewModels
{
    public class FavouriteRecipeViewModel : ViewModelBase
    {
        private MemberController _memberController;
        private Member _loggedUser;
        private RecipeController _recipeController;

        public RecipeController RecipeController
        {
            get
            {
                return _recipeController;
            }
            set
            {
                _recipeController = value;
            }
        }

        private ObservableCollection<Recipe> _favoriteRecipe = new ObservableCollection<Recipe>();
        public ObservableCollection<Recipe> FavoriteRecipe
        {
            get
            {
                return _favoriteRecipe;
            }
            set
            {
                _favoriteRecipe = value;
            }
        }
        private ViewModelBase _contentViewModel;
        public ReactiveCommand<Recipe,System.Reactive.Unit> RemoveFavoriteRecipeCommand { get; }

        public FavouriteRecipeViewModel(MemberController memberControler, Member currentUser, RecipeController recipeController)
        {
            LoggedUser = currentUser;
            MemberController = memberControler;
            RecipeController = recipeController;
            RemoveFavoriteRecipeCommand = ReactiveCommand.Create<Recipe>(RemoveFavoriteRecipe);  
            try
            {
                foreach (FavoriteRecipe item in currentUser.FavoriteRecipes)
                {
                    FavoriteRecipe.Add(item.Recipe);
                    Console.WriteLine(item.Recipe);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

        }




        public ViewModelBase ContentViewModel
        {
            get => _contentViewModel;
            set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
        }



        public Member LoggedUser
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
        public void RemoveFavoriteRecipe(Recipe recipe)
        {
            MemberController.DeleteAFavRecipe(recipe, _loggedUser);
        }   
                
    }
}
