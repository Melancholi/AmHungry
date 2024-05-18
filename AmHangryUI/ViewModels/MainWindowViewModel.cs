using System.Reactive.Linq;
using ReactiveUI;
using System;
using UserNameSpace;
using System.Collections.Generic;
namespace AmHangryUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _contentViewModel;
    public RecipeContext RecipeContext { get; set; }
    public MemberController MemberController { get; set; }
    public RecipeController RecipeController { get; set; }
    public IngredientController IngredientController { get; set; }
    public User? loggedUser;
    public bool _visibleNavigation;

    public string _title;
    public string Title
    {
        get => _title;
        private set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    public ViewModelBase ContentViewModel
    {
        get => _contentViewModel;
        private set => this.RaiseAndSetIfChanged(ref _contentViewModel, value);
    }

    public bool VisibleNavigation
    {
        get => _visibleNavigation;
        private set => this.RaiseAndSetIfChanged(ref _visibleNavigation, value);
    }
    public ReactiveCommand<System.Reactive.Unit, System.Reactive.Unit> Logout { get; }
    public ReactiveCommand<Recipe, System.Reactive.Unit> Test { get; }

    public ReactiveCommand<Ingredient, System.Reactive.Unit> IngDetails { get; }
    public MainWindowViewModel()
    {
        RecipeContext = new RecipeContext();
        MemberController = new MemberController(RecipeContext);
        RecipeController = new RecipeController(RecipeContext);
        IngredientController = new IngredientController(RecipeContext);

        Logout = ReactiveCommand.Create(() => { ShowLogin(); });
        Test = ReactiveCommand.Create<Recipe>(RecipeDetails);
        if(loggedUser.Username == "member1"){
            IngDetails = ReactiveCommand.Create<Ingredient>(IngredientDetails);
        }
        ShowLogin();
    }
    private void ShowLogin()
    {
        VisibleNavigation = false;
        LoginViewModel vm = new(MemberController);
        ContentViewModel = vm;

        vm.Register.Subscribe(_ =>
        {
            try
            {
                HomePage(vm.RegisterUser());
            }
            catch (ArgumentException e)
            {
                vm.ShowError(e.Message);
            }
        });
        vm.Login.Subscribe(_ =>
        {
            try
            {
                HomePage(vm.LoginUser());
            }
            catch (ArgumentException e)
            {
                vm.ShowError(e.Message);
                ContentViewModel = vm;
            }
        });
    }

    public void HomePage(User currentUser)
    {
        VisibleNavigation = true;
        loggedUser = currentUser;
        UserHomeView();
    }

    public void UserHomeView()
    {
        Title="Home Page";
        ContentViewModel = new UserHomeViewModel(loggedUser);
    }


    //Navigate to create recipe view from userHomeView
    public void CreateRecipe()
    {
        Title="Create Recipe";
        var vm = new CreateRecipeViewModel(RecipeController, IngredientController, loggedUser);
        ContentViewModel = vm;
    }

    public void RecipeDetails(Recipe recipe)
    {
        //List<Recipe> test = RecipeController.getAllRecipesDB(); //test
        //Recipe recipe = test[test.Count - 1]; //test

        Title="Recipe Details";
        var vm = new RecipeDisplayViewModel(recipe, MemberController, (Member)loggedUser);
        ContentViewModel = vm;
    }

    public void IngredientDetails(Ingredient ingredient)
    {
        Title = "Ingredient Details";
        var vm = new IngredientDisplayViewModel(ingredient);
        ContentViewModel = vm;
    }

    public void SearchView()
    {
        Title="Search View";
        var vm = new SearchViewModel(RecipeController);
        ContentViewModel = vm;
    }

    public void LogOut()
    {
        loggedUser = null;
        ShowLogin();
    }

    public void RecentRecipeView()
    {
        Title = "Recent Recipe View";
        var vm = new RecentRecipeViewModel((Member)loggedUser);
        ContentViewModel = vm;
    }

    public void IngredientsView()
    {
        Title = "Ingredients View";
        var vm = new IngredientsViewModel(IngredientController);
        ContentViewModel = vm;
    }
}
