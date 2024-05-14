using System.Reactive.Linq;
using ReactiveUI;
using System;
using UserNameSpace;
namespace AmHangryUI.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    private ViewModelBase _contentViewModel;

    public RecipeContext recipeContext;
    public MemberController _mc;
    public RecipeController _rc;
    public IngredientController _ic;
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
        RecipeContext rc = new();
        _rc = new RecipeController(rc);
        _ic = new IngredientController(rc);

        //CreateRecipe();
        ShowLogin();
    }

    private void ShowLogin()
    {
        VisibleNavigation = false;
        RecipeContext rc = new();
        recipeContext = rc;
        _mc = new MemberController(recipeContext);
        LoginViewModel vm = new(_mc);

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
        ContentViewModel=new UserHomeViewModel(loggedUser);
    }

    //Navigate to create recipe view from userHomeView
    public void CreateRecipe()
    {
        _rc = new RecipeController(recipeContext);
        var vm = new CreateRecipeViewModel(_rc, _ic, loggedUser);
        ContentViewModel = vm;
    }
}
