using System.Reactive.Linq;
using ReactiveUI;
using System;
using UserNameSpace;
using System.Collections.Generic;
namespace AmHangryUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _contentViewModel;
    public RecipeContext recipeContext;
    public MemberController memberController;
    public RecipeController recipeController;
    public IngredientController ingredientController;
    public bool _visibleNavigation;
    public User? loggedUser;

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


    public MainWindowViewModel()
    {
        Logout = ReactiveCommand.Create(() => { ShowLogin(); });
        recipeContext = new RecipeContext();
        recipeController = new RecipeController(recipeContext);
        ingredientController = new IngredientController(recipeContext);
        memberController = new MemberController(recipeContext);
        //CreateRecipe();
        ShowLogin();
    }

    private void ShowLogin()
    {
        VisibleNavigation = false;
        LoginViewModel vm = new(memberController);

        vm.Register.Subscribe(_ =>
        {
            try
            {
                HomePage(vm.RegisterUser());
            }
            catch (ArgumentException)
            {
                vm.ShowError();
            }
        });
        vm.LogIn.Subscribe(_ =>
        {
            try
            {
                HomePage(vm.LoginUser());
            }
            catch (ArgumentException)
            {
                vm.ShowError();
                ContentViewModel = vm;
            }
        });
        ContentViewModel = vm;
    }

    public void HomePage(User currentUser)
    {
        VisibleNavigation = true;
        ContentViewModel = new UserHomeViewModel(currentUser);
        loggedUser = currentUser;
    }

    public void UserHomeView()
    {
        ContentViewModel = new UserHomeViewModel(loggedUser);
    }

    //Navigate to create recipe view from userHomeView
    public void CreateRecipe()
    {
        var vm = new CreateRecipeViewModel(recipeController, ingredientController, loggedUser);
        ContentViewModel = vm;
    }

    public void RecipeDetails()
    {
        List<Recipe> test=recipeController.getAllRecipesDB(); //test
        Recipe recipe = test[test.Count - 1]; //test
        var vm = new RecipeDisplayViewModel(recipe, memberController, (Member)loggedUser);
        ContentViewModel = vm;
    }


    public void SearchRecipe()
    {

    }
}
