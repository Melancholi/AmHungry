using System.Runtime.CompilerServices;
using UserNameSpace;

public class Program // application (TEST VERSION) for testing purposes 
{
    //----------------//
    // HELPER METHODS //
    //----------------//
    public static int inputOptionValidator(int max) // to validate the user's choice from a list of options they picked
    {
        bool valid = false;
        int input = 0;
        do
        {
            try
            {
                input = Convert.ToInt32(Console.ReadLine());
                if (input <= max && input > 0)
                {
                    valid = true;
                }
                else
                {
                    valid = false;
                    Console.WriteLine("Invalid Selection. Please enter a number between 1 and " + max + ".");
                }
            }
            catch (FormatException e)
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                valid = false;
            }
        } while (valid == false);

        return input;
    }

    public static String inputStringValidator()
    {
        String input;
        do
        {
            input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Please enter a valid input!");
            }
        } while (input == null | input == "");
        return input;
    }

    public static int inputIntValidator()
    {
        int userInput;
        bool isValid = false;

        while (!isValid)
        {
            string input = Console.ReadLine();
            isValid = int.TryParse(input, out userInput) && userInput > 0;
            if (!isValid)
            {
                Console.WriteLine("Invalid input. Please enter a valid integer (above 0).");
            }
            return userInput;

        }

        return -1;
    }





    public static void Main(string[] args)
    {
        ConsoleWriter writer = new ConsoleWriter();
        List<Member> members = new List<Member> // Mock
        {
            new Member("member1", "passwd1"),
            new Member("member2", "passwd2"),
        };
        //users[0].OwnedRecipes = {};
        List<Admin> admins = new List<Admin>{
            new Admin("admin1", "passwd1"),
            new Admin("admin2", "passwd2")
        };

        List<Ingredient> ingredients = new List<Ingredient>
        {
            new Ingredient("Tomatoes", "Vegetables", 1, 0, 2, 3, 150, Unit.Gram),
            new Ingredient("Chicken Breast", "Meat", 25, 3, 0, 10, 150, Unit.Gram),
            new Ingredient("Rice", "Grains", 4, 1, 0, 20, 150, Unit.Gram)
        };

        MemberController memberController = new MemberController(members);
        AdminController adminController = new AdminController(admins);
        RecipeController recipeController = new RecipeController(new MockRecipeDatabase());
        IngredientController ingredientController = new IngredientController(ingredients);

        bool login;
        bool isExit;
        List<string> userActions = new List<string>();
        string input;
        bool isExitProgram = false;
        do
        {
            do
            {
                login = false;
                isExit = false;
                Console.Clear();
                Console.WriteLine("Welcome! Pick how would you like to login as!");
                List<string> typeOfAccountOptions = new List<string> { "Member", "Admin", "Exit" };
                ConsoleWriter.DisplayOptions(typeOfAccountOptions);
                input = ConsoleReader.getValidStringFromOptions(typeOfAccountOptions);
                userActions = new List<string>();
                bool validLogin = false;
                switch (input)
                {
                    case "Member":
                        userActions = new List<string> { "General Search (D)", "Recipe Creation (D)", "Modify/View Favorite Recipe List", "Update My Recipe", "View My Recipe", "Modify My Account","Check Recipe Search History (D)", "Rate a Recipe", "Exit and Log out" };
                        Console.WriteLine("Do you have an account with us?");
                        List<string> accountOptions = new List<string> { "Yes", "No", "Exit" };
                        ConsoleWriter.DisplayOptions(accountOptions);
                        input = ConsoleReader.getValidStringFromOptions(accountOptions);
                        string usr;
                        string pwd;
                        Console.Clear();
                        switch (input)
                        {
                            case "Yes":
                                Console.WriteLine("Hello Member!");
                                Console.WriteLine("Enter your username");
                                usr = inputStringValidator();
                                Console.WriteLine("Enter your password");
                                pwd = inputStringValidator();
                                validLogin = memberController.VerifyLogin(usr, pwd);
                                break;
                            case "No":
                                Console.WriteLine("Time to make an account!");
                                Console.WriteLine("Enter your new username");
                                usr = ConsoleReader.getValidString();
                                Console.WriteLine("Enter your new password");
                                pwd = ConsoleReader.getValidString();
                                memberController.CreateMember(usr, pwd);
                                validLogin = memberController.VerifyLogin(usr,pwd);
                                ConsoleWriter.ClearWithEnter();
                                break;
                            case "Exit":
                                login = true;
                                isExit = true;
                                break;
                        }
                        break;
                    case "Admin":
                        Console.Clear();
                        userActions = new List<string> { "General Search (D)", "All Recipe Modifications", "All Account Modifications", "All Rating Modifications", "Exit and Log out" };
                        writer.WriteLine("Hello Admin.");
                        Console.WriteLine("Enter your username");
                        usr = inputStringValidator();
                        Console.WriteLine("Enter your password");
                        pwd = inputStringValidator();
                        validLogin = adminController.VerifyLogin(usr, pwd);
                        ConsoleWriter.ClearWithEnter();
                        break;
                    case "Exit":
                        isExit = true;
                        login = true;
                        isExitProgram = true;
                        break;
                }
                if (isExit == false)
                {
                    if (validLogin)
                    {
                        login = true;
                    }
                    else
                    {
                        Console.WriteLine("username or password incorrect. Please try again");
                        ConsoleWriter.ClearWithEnter();
                    }
                }
            } while (login == false);

            while (isExit == false)
            {
                Console.Clear();
                Console.WriteLine("Welcome to AMHANGRY!");
                ConsoleWriter.DisplayOptions(userActions);
                input = ConsoleReader.getValidStringFromOptions(userActions);

                switch (input)
                {

                    case "General Search (D)":
                        ///----------------------
                        ///GENERAL SEARCH SECTION
                        ///----------------------

                        bool back = false;
                        do
                        {
                            int optionSearch = 0;

                            Console.WriteLine("How do you want to search?");
                            Console.WriteLine("1. By Recipe name");
                            Console.WriteLine("2. By User's name");
                            Console.WriteLine("3. By Description");
                            Console.WriteLine("4. By Time");
                            Console.WriteLine("5. By Rating");
                            Console.WriteLine("6. By Servings");
                            Console.WriteLine("7. By Ingredients");
                            Console.WriteLine("8. By Tags");
                            Console.WriteLine("9. Show all recipes");
                            Console.WriteLine("10. Go back");

                            optionSearch = inputOptionValidator(10);
                            List<Recipe> recipelist = new List<Recipe>();

                            switch (optionSearch)
                            {
                                case 1:
                                    Console.WriteLine("Enter the recipe name");
                                    input = inputStringValidator();
                                    recipelist = recipeController.SearchByName(input);
                                    break;
                                case 2:
                                    Console.WriteLine("Enter the user's name");
                                    string user = inputStringValidator();
                                    recipelist = recipeController.SearchByUser(user);
                                    break;
                                case 3:
                                    Console.WriteLine("Enter the description");
                                    string description = inputStringValidator();
                                    recipelist = recipeController.SearchByDescription(description);
                                    break;
                                case 4:
                                    Console.WriteLine("Enter the maximum time");
                                    int time = inputIntValidator();
                                    recipelist = recipeController.SearchByTime(time);
                                    break;
                                case 5:
                                    Console.WriteLine("Enter the minimum rating (1-5)");
                                    int rating = inputIntValidator();
                                    recipelist = recipeController.SearchByRating(rating);
                                    break;
                                case 6:
                                    Console.WriteLine("Enter the minimum servings (min 1)");
                                    int servings = inputIntValidator();
                                    recipelist = recipeController.SearchByServings(servings);
                                    break;
                                case 7:
                                    Console.WriteLine("Enter a list of ingredients, type 'done' when you have entered everything");
                                    List<string> inputIngredients = new List<string>();
                                    bool done = false;
                                    while (done == false)
                                    {
                                        string ingredient = inputStringValidator();
                                        if (ingredient.Equals("done"))
                                        {
                                            done = true;
                                        }
                                        else
                                        {
                                            inputIngredients.Add(ingredient);
                                        }
                                    }

                                    string choice = "";
                                    do
                                    {
                                        Console.WriteLine("Do you want to search recipes with exact ingredients only? y/n");
                                        choice = inputStringValidator();
                                        if (choice.Equals("y"))
                                        {
                                            recipelist = recipeController.SearchByExactIngredients(inputIngredients);
                                        }
                                        else if (choice.Equals("n"))
                                        {
                                            recipelist = recipeController.SearchByIngredients(inputIngredients);
                                        }
                                    } while (!choice.Equals("y") && !choice.Equals("n"));
                                    break;

                                case 8:
                                    Console.WriteLine("Enter a list of tags, type 'done' when you have finished entering everything");
                                    List<string> tags = new List<string>();
                                    bool isTagsDone = false;
                                    while (isTagsDone == false)
                                    {
                                        string tag = inputStringValidator();
                                        if (tag.Equals("done"))
                                        {
                                            isTagsDone = true;
                                        }
                                        else
                                        {
                                            tags.Add(tag);
                                        }
                                    }

                                    recipelist = recipeController.SearchByTag(tags);
                                    break;
                                case 9:
                                    recipelist = recipeController.Recipes;
                                    break;
                                case 10:
                                    back = true;
                                    break;

                            }

                            if (back == false)
                            {
                                foreach (Recipe recipe in recipelist)
                                {
                                    Console.WriteLine("-------------------");
                                    Console.WriteLine(recipe);
                                    memberController.CurrentMember.addSearchRecipe(recipe);
                                }
                                ConsoleWriter.ClearWithEnter();
                            }

                        } while (back == false);
                        break;

                    case "Recipe Creation (D)":
                        ///----------------------
                        ///CREATE RECIPE SECTION 
                        ///----------------------
                        Console.WriteLine("Enter the name of the recipe");
                        string recipeName = inputStringValidator();

                        Console.WriteLine("Enter a short description of your recipe");
                        string recipeDescription = inputStringValidator();

                        Console.WriteLine("Enter the duration of preparation time in mins");
                        double recipePreparationTime = inputIntValidator();

                        Console.WriteLine("Enter the duration of cooking time in mins");
                        double recipeCookingTime = inputIntValidator();

                        Console.WriteLine("How many steps of instruction does your recipe have ?");
                        int steps = inputIntValidator();
                        List<string> recipeInstructions = new List<string>();

                        for (int i = 0; i < steps; i++)
                        {
                            Console.WriteLine("Enter step " + (i + 1) + "'s instruction");
                            string instruction = inputStringValidator();
                            recipeInstructions.Add(instruction);
                        }

                        Console.WriteLine("How many tags does your recipe have ?");
                        int qtyTags = inputIntValidator();
                        List<string> recipeTags = new List<string>();

                        for (int i = 0; i < qtyTags; i++)
                        {
                            Console.WriteLine("Enter tag #" + (i + 1));
                            string tag = inputStringValidator();
                            recipeTags.Add(tag);
                        }

                        List<RecipeIngredient> recipeIngredients = new List<RecipeIngredient>();
                        Console.WriteLine("How many ingredients does your recipe need ?");
                        int qty = inputIntValidator();

                        for (int i = 0; i < qty; i++)
                        {
                            bool valid = false;
                            while (!valid)
                            {
                                Console.WriteLine("Enter ingredient #" + (i + 1));
                                string ingredient = inputStringValidator();
                                List<Ingredient> ingredientDB = ingredientController.SearchByExactName(ingredient); //
                                if (ingredientDB.Count() != 0)
                                {
                                    Console.WriteLine("Enter the quantity in " + ingredientDB[0].IngredientUnit.ToString());
                                    int quantity = inputIntValidator();

                                    RecipeIngredient recipeIngredient = new RecipeIngredient();
                                    recipeIngredient.Quantity = quantity;
                                    recipeIngredient.IngredientProperty = ingredientDB[0];

                                    recipeIngredients.Add(recipeIngredient);
                                    valid = true;
                                }
                                else
                                {
                                    Console.WriteLine("This ingredient name doesnt exist in the db");
                                }
                            }
                        }

                        Console.WriteLine("Enter the amount of servings");
                        int recipeServings = inputIntValidator();
                        try
                        {
                            recipeController.CreateRecipe(recipeName, memberController.CurrentMember, recipeDescription, recipePreparationTime, recipeCookingTime, recipeInstructions, recipeTags, recipeServings, recipeIngredients);
                            Console.WriteLine("The new recipe is created!");
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine("One of the field contains invalid input! Therefore, the recipe isn't created");
                        }
                        ConsoleWriter.ClearWithEnter();

                        break;

                    case "Modify/View Favorite Recipe List":
                        ///----------------------
                        ///MODIFY/VIEW YOUR FAVORITE RECIPE LIST SECTION
                        ///----------------------
                        Console.WriteLine("What would you like to do ?");
                        Console.WriteLine("1. Add a recipe to your favorite list");
                        Console.WriteLine("2. Delete a recipe from your favorite list");
                        Console.WriteLine("3. Show your favorite list");
                        Console.WriteLine("4. Go back");
                        int optionFavorite = inputOptionValidator(4);

                        switch (optionFavorite)
                        {
                            case 1:
                                List<Recipe> recipes = recipeController.Recipes;
                                List<string> recipeNames = new List<string>();
                                foreach (Recipe recipe in recipes)
                                {
                                    recipeNames.Add(recipe.Name);
                                }
                                ConsoleWriter.DisplayOptions(recipeNames);
                                Console.WriteLine("Enter which recipe you would like to add to your favourites!");
                                string nameSelected = ConsoleReader.getValidStringFromOptions(recipeNames);
                                foreach (Recipe recipe in recipes)
                                {
                                    if (nameSelected == recipe.Name)
                                    {
                                        memberController.AddFavRecipe(recipe);
                                    }
                                }
                                break;
                            case 2:
                                List<Recipe> recipeList = recipeController.Recipes;
                                foreach (Recipe displayedRecipe in recipeList)
                                {
                                    Console.WriteLine("-------------------");
                                    Console.WriteLine(displayedRecipe);
                                }
                                Console.WriteLine("Enter which recipe you would like to delete from your favourites!");
                                recipes = recipeController.Recipes;
                                recipeNames = new List<string>();
                                foreach (Recipe recipe in recipes)
                                {
                                    recipeNames.Add(recipe.Name);
                                }
                                nameSelected = ConsoleReader.getValidStringFromOptions(recipeNames);
                                foreach (Recipe recipe in recipes)
                                {
                                    if (nameSelected == recipe.Name)
                                    {
                                        memberController.DeleteAFavRecipe(recipe);
                                    }
                                }
                                break;
                            case 3:
                                memberController.ListFavoriteRecipes();
                                break;
                        }
                        ConsoleWriter.ClearWithEnter();
                        break;
                    case "Update My Recipe":
                        ///----------------------
                        ///UPDATE RECIPE SECTION
                        ///----------------------
                        Console.WriteLine("What's the recipe name?");
                        string recipeToBeModified = inputStringValidator();
                        List<Recipe> searchRecipe = recipeController.SearchByName(recipeToBeModified);
                        bool goback = false;
                        if (searchRecipe.Count == 0)
                        {
                            Console.WriteLine("Can't modify the recipe because the recipe isn't available in the database");
                        }
                        else if (!searchRecipe[0].Owner.Username.Equals(memberController.CurrentMember.Username) /*&& currentUser isn't an admin*/ )
                        {
                            Console.WriteLine("Cannot modify a recipe that doesn't belong to you!");
                        }
                        else
                        {
                            Recipe currentRecipe = searchRecipe[0];
                            recipeController.SetCurrentRecipe(currentRecipe);
                            do
                            {
                                Console.WriteLine("What would you like to modify?");
                                Console.WriteLine("1. Update the recipe name");
                                Console.WriteLine("2. Update the recipe description");
                                Console.WriteLine("3. Update the recipe preparation time");
                                Console.WriteLine("4. Update the recipe cooking time");
                                Console.WriteLine("5. Update the recipe servings");
                                Console.WriteLine("6. Update the recipe instructions");
                                Console.WriteLine("7. Update the recipe tags");
                                Console.WriteLine("8. Update the recipe ingredients");
                                Console.WriteLine("9. Go back");
                                int updateOption = inputOptionValidator(9);

                                switch (updateOption)
                                {
                                    case 1:
                                        Console.WriteLine("Enter the new recipe name");
                                        string name = inputStringValidator();
                                        recipeController.UpdateRecipeName(name);
                                        break;

                                    case 2:
                                        Console.WriteLine("Enter the new recipe description");
                                        string description = inputStringValidator();
                                        recipeController.UpdateRecipeDescription(description);
                                        break;
                                    case 3:
                                        Console.WriteLine("Enter the new recipe preparation time");
                                        double preparationTime = Convert.ToDouble(inputStringValidator());
                                        recipeController.UpdatePreparationTime(preparationTime);
                                        break;
                                    case 4:
                                        Console.WriteLine("Enter the new recipe cooking time");
                                        double cookingTime = Convert.ToDouble(inputStringValidator());
                                        recipeController.UpdateCookingTime(cookingTime);
                                        break;
                                    case 5:
                                        Console.WriteLine("Enter the new recipe servings");
                                        int servings = Convert.ToInt32(inputStringValidator());
                                        recipeController.UpdateRecipeServing(servings);
                                        break;
                                    case 6:
                                        Console.WriteLine("Enter the new recipe instructions, type 'done' when you're done");
                                        List<string> instructions = new List<string>();
                                        bool done = false;

                                        while (done == false)
                                        {
                                            string instruction = inputStringValidator();
                                            if (instruction.Equals("done"))
                                            {
                                                done = true;
                                            }
                                            else
                                            {
                                                instructions.Add(instruction);
                                            }

                                        }
                                        recipeController.UpdateRecipeInstructions(instructions);
                                        break;
                                    case 7:
                                        Console.WriteLine("Enter the new recipe tags, type 'done' when you're done");
                                        List<string> tags = new List<string>();
                                        bool isTagDone = false;

                                        while (isTagDone == false)
                                        {
                                            string tag = inputStringValidator();
                                            if (tag.Equals("done"))
                                            {
                                                isTagDone = true;
                                            }
                                            else
                                            {
                                                tags.Add(tag);
                                            }
                                        }
                                        recipeController.UpdateRecipeTags(tags);
                                        break;
                                    case 8:
                                        Console.WriteLine("Enter the new recipe ingredients, type 'done' when you're done");
                                        List<Ingredient> inputIngredients = new List<Ingredient>();
                                        bool isIngredientsDone = false;

                                        while (isIngredientsDone == false)
                                        {
                                            string ingredient = inputStringValidator();
                                            if (ingredient.Equals("done"))
                                            {
                                                isIngredientsDone = true;
                                            }
                                            else
                                            {
                                                //a way to create the Ingredient type based on the user's ingredient string input
                                            }
                                        }

                                        //recipeController.UpdateRecipeIngredients(ingredients);
                                        break;
                                    case 9:
                                        goback = true;
                                        break;
                                }
                            } while (goback == false);

                        }
                        break;

                    case "View My Recipe":
                        ///----------------------
                        ///VIEW OWNER RECIPES SECTION
                        ///----------------------
                        memberController.ListOwnedRecipes();
                        ConsoleWriter.ClearWithEnter();
                        break;

                    case "Modify My Account":
                        ///----------------------
                        ///MODIFY ACCOUNT SETTINGS SECTION
                        ///----------------------
                        ///
                        Console.WriteLine("Welcome To Account Modfying Settings! What would yould you like to do today?");
                        List<string> userAccountOptions = new List<string> { "View My Account Details", "Update My Password", "Update My Profile Picture", "Update My Description", "Remove My Profile Picture", "Remove My Description", "Delete My Account" };
                        ConsoleWriter.DisplayOptions(userAccountOptions);
                        input = ConsoleReader.getValidStringFromOptions(userAccountOptions);
                        switch (input)
                        {
                            case "View My Account Details":
                                memberController.ViewMyAccountDetails();
                                break;
                            case "Update My Password":
                                Console.WriteLine("Enter the new password you would like to have!");
                                string newPassword = ConsoleReader.getValidString();
                                memberController.UpdatePassword(newPassword);
                                ConsoleWriter.ClearWithEnter();
                                break;
                            case "Update My Profile Picture":
                                Console.WriteLine("Enter the new profile picture link you would like to have!");
                                string newProfilePicture = ConsoleReader.getValidString();
                                memberController.UpdateProfilePicture(newProfilePicture);
                                ConsoleWriter.ClearWithEnter();
                                break;
                            case "Update My Description":
                                Console.WriteLine("Enter the new description you would like to have!");
                                string newDescription = ConsoleReader.getValidString();
                                memberController.UpdateUserDescription(newDescription);
                                ConsoleWriter.ClearWithEnter();
                                break;
                            case "Remove My Profile Picture":
                                memberController.RemoveProfilePicture();
                                ConsoleWriter.ClearWithEnter();
                                break;
                            case "Remove My Description":
                                memberController.RemoveMemberDescription();
                                ConsoleWriter.ClearWithEnter();
                                break;
                            case "Delete My Account":
                                memberController.DeleteMyAccount();
                                isExit = true;
                                ConsoleWriter.ClearWithEnter();
                                break;
                        }
                        break;

                    case "Check Recipe Search History (D)":
                        ///----------------------
                        ///CHECK RECIPE SEARCH HISTORY SECTION
                        ///----------------------
                        memberController.ListRecentSearches();
                        ConsoleWriter.ClearWithEnter();
                        break;
                    case "Rate a Recipe":
                        ///----------------------
                        ///RATE A RECIPE SECTION
                        ///----------------------
                        Console.WriteLine("What's the recipe name that you'd like to rate?");
                        string recipeRating = inputStringValidator();
                        List<Recipe> searchRecipes = recipeController.SearchByName(recipeRating);
                        if (searchRecipes.Count == 0)
                        {
                            Console.WriteLine("Can't rate the recipe because the recipe isn't available in the database");
                        }
                        else
                        {
                            recipeController.SetCurrentRecipe(searchRecipes[0]);
                            Console.WriteLine("Enter your rating for the recipe");
                            int rating = Convert.ToInt32(inputStringValidator());

                            recipeController.RateRecipe(memberController.CurrentMember.Username, rating);
                        }
                        break;

                    case "All Recipe Modifications":
                        userAccountOptions = new List<string> { "Update A Recipe", "Delete A Recipe", "Go back" };
                        ConsoleWriter.DisplayOptions(userAccountOptions);
                        input = ConsoleReader.getValidStringFromOptions(userAccountOptions);
                        switch (input)
                        {
                            case "Update A Recipe":
                                List<Recipe> myRecipes = recipeController.Recipes;
                                List<String> recipeNames = new List<string>();
                                foreach (Recipe recipe in myRecipes)
                                {
                                    recipeNames.Add(recipe.Name);
                                }
                                Console.WriteLine("Which recipe would you like to update?");
                                ConsoleWriter.DisplayOptions(recipeNames);
                                int position = ConsoleReader.getValidStringFromOptionsReturnPosition(recipeNames);
                                Recipe recipeToUpdate = myRecipes[position];
                                recipeController.CurrentRecipe = recipeToUpdate;
                                Console.Clear();
                                goback = false;
                                do
                                {
                                    Console.WriteLine("What would you like to modify?");
                                    Console.WriteLine("1. Update the recipe name");
                                    Console.WriteLine("2. Update the recipe description");
                                    Console.WriteLine("3. Update the recipe preparation time");
                                    Console.WriteLine("4. Update the recipe cooking time");
                                    Console.WriteLine("5. Update the recipe servings");
                                    Console.WriteLine("6. Update the recipe instructions");
                                    Console.WriteLine("7. Update the recipe tags");
                                    Console.WriteLine("8. Update the recipe ingredients");
                                    Console.WriteLine("9. Go back");
                                    int updateOption = inputOptionValidator(9);
                                    switch (updateOption)
                                    {
                                        case 1:
                                            Console.WriteLine("Enter the new recipe name");
                                            string name = inputStringValidator();
                                            recipeController.UpdateRecipeName(name);
                                            break;

                                        case 2:
                                            Console.WriteLine("Enter the new recipe description");
                                            string description = inputStringValidator();
                                            recipeController.UpdateRecipeDescription(description);
                                            break;
                                        case 3:
                                            Console.WriteLine("Enter the new recipe preparation time");
                                            double preparationTime = Convert.ToDouble(inputStringValidator());
                                            recipeController.UpdatePreparationTime(preparationTime);
                                            break;
                                        case 4:
                                            Console.WriteLine("Enter the new recipe cooking time");
                                            double cookingTime = Convert.ToDouble(inputStringValidator());
                                            recipeController.UpdateCookingTime(cookingTime);
                                            break;
                                        case 5:
                                            Console.WriteLine("Enter the new recipe servings");
                                            int servings = Convert.ToInt32(inputStringValidator());
                                            recipeController.UpdateRecipeServing(servings);
                                            break;
                                        case 6:
                                            Console.WriteLine("Enter the new recipe instructions, type 'done' when you're done");
                                            List<string> instructions = new List<string>();
                                            bool done = false;

                                            while (done == false)
                                            {
                                                string instruction = inputStringValidator();
                                                if (instruction.Equals("done"))
                                                {
                                                    done = true;
                                                }
                                                else
                                                {
                                                    instructions.Add(instruction);
                                                }

                                            }
                                            recipeController.UpdateRecipeInstructions(instructions);
                                            break;
                                        case 7:
                                            Console.WriteLine("Enter the new recipe tags, type 'done' when you're done");
                                            List<string> tags = new List<string>();
                                            bool isTagDone = false;

                                            while (isTagDone == false)
                                            {
                                                string tag = inputStringValidator();
                                                if (tag.Equals("done"))
                                                {
                                                    isTagDone = true;
                                                }
                                                else
                                                {
                                                    tags.Add(tag);
                                                }
                                            }
                                            recipeController.UpdateRecipeTags(tags);
                                            break;
                                        case 8:
                                            Console.WriteLine("Enter the new recipe ingredients, type 'done' when you're done");
                                            List<Ingredient> inputIngredients = new List<Ingredient>();
                                            bool isIngredientsDone = false;

                                            while (isIngredientsDone == false)
                                            {
                                                string ingredient = inputStringValidator();
                                                if (ingredient.Equals("done"))
                                                {
                                                    isIngredientsDone = true;
                                                }
                                                else
                                                {
                                                    //a way to create the Ingredient type based on the user's ingredient string input
                                                }
                                            }
                                            //recipeController.UpdateRecipeIngredients(ingredients);
                                            break;
                                        case 9:
                                            goback = true;
                                            break;
                                    }
                                    recipeController.ConfirmUpdate();
                                } while (goback == false);
                                break;
                            case "Delete A Recipe (D)":
                                myRecipes = recipeController.Recipes;
                                recipeNames = new List<string>();
                                foreach (Recipe recipe in myRecipes)
                                {
                                    recipeNames.Add(recipe.Name);
                                }
                                Console.WriteLine("Which recipe would you like to delete?");
                                ConsoleWriter.DisplayOptions(recipeNames);
                                position = ConsoleReader.getValidStringFromOptionsReturnPosition(recipeNames);
                                Recipe recipeToDelete = myRecipes[position];
                                recipeController.DeleteRecipe(recipeToDelete);
                                Console.WriteLine("You have deleted : - " + recipeToDelete.Name + " - successfully!");
                                ConsoleWriter.ClearWithEnter();
                                break;
                            case "Go back":
                                break;
                        }
                        break;
                    case "All Ingredients Modifications":
                        userAccountOptions = new List<string> { "Update An Ingredient", "Delete An ingredient" };
                        ConsoleWriter.DisplayOptions(userAccountOptions);
                        ConsoleReader.getValidStringFromOptions(userAccountOptions);
                        break;
                    case "All Account Modifications":
                        break;
                    case "All Rating Modifications":
                        break;
                    case "Exit and Log out":
                        isExit = true;
                        break;
                }
            }
        } while (!isExitProgram);
        Console.Clear();
        Console.WriteLine("Thank you for using Amhangry! Have a nice day.");
    }



}