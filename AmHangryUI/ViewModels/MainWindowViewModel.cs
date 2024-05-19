using System.Reactive.Linq;
using ReactiveUI;
using System;
using UserNameSpace;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
    
    private string _username;
    
    public string Username
    {
        get => _username;
        set => this.RaiseAndSetIfChanged(ref _username, value);
    }
    public string _title;
    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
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
    public ReactiveCommand<Recipe, System.Reactive.Unit> ShowRecipe { get; }
    public MainWindowViewModel()
    {
        RecipeContext = new RecipeContext();
        MemberController = new MemberController(RecipeContext);
        RecipeController = new RecipeController(RecipeContext);
        IngredientController = new IngredientController(RecipeContext);
        Logout = ReactiveCommand.Create(() => { ShowLogin(); });
        ShowRecipe = ReactiveCommand.Create<Recipe>(RecipeDetails);
        ShowLogin();
    }

    private void ShowLogin()
    {
        VisibleNavigation = false;
        LoginViewModel vm = new(MemberController);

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
        ContentViewModel = vm;
    }

    public void HomePage(User currentUser)
    {
        VisibleNavigation = true;
        loggedUser = currentUser;
        UserHomeView();
    }

    public void UserHomeView()
    {
        Title = "🔥🔥Home Page🔥🔥";
        ContentViewModel = new UserHomeViewModel(loggedUser);
    }


    //Navigate to create recipe view from userHomeView
    public void CreateRecipe()
    {
        Title = "🔥🔥Create Recipe🔥🔥";
        var vm = new CreateRecipeViewModel(RecipeController, IngredientController, loggedUser);
        ContentViewModel = vm;
    }

    public void RecipeDetails(Recipe recipe)
    {
        //List<Recipe> test = RecipeController.getAllRecipesDB(); //test
        //Recipe recipe = test[test.Count - 1]; //test

        Title = "🔥🔥Recipe Details🔥🔥";
        var vm = new RecipeDisplayViewModel(recipe, MemberController, (Member)loggedUser);
        ContentViewModel = vm;
    }
    /// <summary>
    /// Changes views to display the current user's recipes.
    /// </summary>
    public void OwnedRecipesView(){
        Title="My Recipes";
        var vm = new OwnedRecipesDisplayViewModel(MemberController, (Member) loggedUser);
        ContentViewModel = vm;
    }

    public void SearchView()
    {
        Title = "🔥🔥Search View🔥🔥";
        var vm = new SearchViewModel(RecipeController,IngredientController);
        ContentViewModel = vm;
    }
    public void ProfileView()
    {
        Title = "🔥🔥My Profile🔥🔥";
        var vm = new ProfileViewModel(MemberController, loggedUser);
        ContentViewModel = vm;
    }
    public void EditUsernameView()
    {
        Title = "🔥🔥Edit Username🔥🔥";
        var vm = new EditUsernameViewModel(MemberController, loggedUser);
        ContentViewModel = vm;
    }
    public void EditDescriptionView()
    {
        Title = "🔥🔥Edit Description🔥🔥";
        var vm = new EditDescriptionViewModel(MemberController, loggedUser);
        ContentViewModel = vm;
    }



}
