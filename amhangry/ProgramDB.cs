public class ProgramDB{
    static void Main(string[] args){
        Console.WriteLine("Welcome to AmHangry!");

        RecipeContext db = new RecipeContext();
        ConsoleWriter writer = new ConsoleWriter();
        MemberController memberService = new MemberController(db);
        IngredientController ingredientService = new IngredientController(db);
        RecipeController recipeService = new RecipeController(db);

        // UnitEntity existing  = ingredientService.GetUnitByName(Unit.Gram);

        // List<UnitEntity> unitEntities = new List<UnitEntity>{
        //     new UnitEntity(Unit.Kilogram),
        //     new UnitEntity(Unit.Milliliter),
        //     new UnitEntity(Unit.Liter),
        // };

        // foreach(UnitEntity singleUnit in unitEntities){
        //     ingredientService.CreateUnitDB(singleUnit);
        // }

    //    Console.WriteLine(existing.UnitEntityId);

        // UnitEntity? unit = db.UnitEntities 
        //     .SingleOrDefault(u => u.UnitEntityId == 1);
    //     ingredientService.CreateIngredientDB(new Ingredient("Avocado", "Grains", 5, 2, 0, 20, 200, existing));

        // List<Ingredient> ingredients = new List<Ingredient>{
        //     new Ingredient("Flour", "Grains", 5, 2, 0, 20, 200, unit),
        //     new Ingredient("Eggs", "Dairy", 6, 5, 1, 3, 100, unit),
        //     new Ingredient("Tomatoes", "Vegetables", 1, 0, 2, 3, 150, unit),
        //     new Ingredient("Chicken Breast", "Meat", 25, 3, 0, 10, 150, unit),
        //     new Ingredient("Rice", "Grains", 4, 1, 0, 20, 150, unit),
        //     new Ingredient("Spinach", "Vegetables", 2, 0, 1, 2, 100, unit),
        //     new Ingredient("Milk", "Dairy", 3, 2, 4, 5, 200, unit),
        // };
        // foreach(Ingredient ingredient in ingredients){
        //     ingredientService.CreateIngredientDB(ingredient);
        // }

        bool exitProgram = false;
        while(!exitProgram)
        {
            string action;
            List<string> userActions;
            userActions = new List<string>{"Create An Account", "Log in", "Exit"};
            ConsoleWriter.DisplayOptions(userActions);
            Console.WriteLine("What would you like to do today?");
            action = ConsoleReader.getValidStringFromOptions(userActions);
            bool exit;

            switch(action){
                case "Create An Account":
                    Console.WriteLine("Enter your new username!");
                    string username = ConsoleReader.getValidString();
                    Console.WriteLine("Enter your new password!");
                    string password = ConsoleReader.getValidString();
                    memberService.CreateMemberDB(username, password);
                break;
                case "Log in":
                    Console.WriteLine("Enter your username!");
                    string loginUsername = ConsoleReader.getValidString();
                    Console.WriteLine("Enter your password!");
                    string loginPassword = ConsoleReader.getValidString();
                    bool login = memberService.VerifyLoginDB(loginUsername, loginPassword);
                    if(login){
                        Console.WriteLine("You have logged in successfully!");
                        ConsoleWriter.ClearWithEnter();
                    } else{
                        Console.WriteLine("Failed to log in!");
                        ConsoleWriter.ClearWithEnter();
                    }
                break;
                case "Exit":
                    exitProgram = true;
                break;
            }

            if(!exitProgram){
                exit = false;
                do{
                    Console.Clear();
                    Console.WriteLine("What would you like to do today?");
                    userActions = new List<string>{"Create Recipe", "Search Recipe", "My Recipe(s) Modification", "Account Modification", "Modify/View Favorite Recipe List", "Exit and Log Out"};
                    bool bigAction = false;
                    ConsoleWriter.DisplayOptions(userActions);
                    action = ConsoleReader.getValidStringFromOptions(userActions);
                    switch (action){
                    case "Create Recipe":
                        Console.WriteLine("Enter the name of the recipe");
                            string recipeName = ConsoleReader.getValidString();

                            Console.WriteLine("Enter a short description of your recipe");
                            string recipeDescription = ConsoleReader.getValidString();

                            Console.WriteLine("Enter the duration of preparation time in mins");
                            double recipePreparationTime = ConsoleReader.getValidInt();

                            Console.WriteLine("Enter the duration of cooking time in mins");
                            double recipeCookingTime = ConsoleReader.getValidInt();

                            Console.WriteLine("How many steps of instruction does your recipe have ?");
                            int steps = ConsoleReader.getValidInt();
                            List<Instruction> recipeInstructions = new List<Instruction>();

                            for (int i = 0; i < steps; i++)
                            {
                                Console.WriteLine("Enter step " + (i + 1) + "'s instruction");
                                string instruction = ConsoleReader.getValidString();
                                recipeInstructions.Add(new Instruction(instruction));
                            }

                            Console.WriteLine("How many tags does your recipe have ?");
                            int qtyTags = ConsoleReader.getValidInt();
                            List<Tag> recipeTags = new List<Tag>();

                            for (int i = 0; i < qtyTags; i++)
                            {
                                Console.WriteLine("Enter tag #" + (i + 1));
                                string tag = ConsoleReader.getValidString();
                                recipeTags.Add(new Tag(tag));
                            }

                            List<RecipeIngredient> recipeIngredients = new List<RecipeIngredient>();
                            Console.WriteLine("How many ingredients does your recipe need ?");
                            int qty = ConsoleReader.getValidInt();

                            for (int i = 0; i < qty; i++)
                            {
                                bool valid = false;
                                while (!valid)
                                {
                                    Console.WriteLine("Enter ingredient #" + (i + 1));
                                    string ingredient = ConsoleReader.getValidString();
                                    List<Ingredient> ingredientDB = ingredientService.SearchByExactNameDB(ingredient); //
                                    if (ingredientDB.Count() != 0)
                                    {
                                        Console.WriteLine("Enter the quantity in " + ingredientDB[0].UnitEntity.ToString());
                                        int quantity = ConsoleReader.getValidInt();

                                        RecipeIngredient recipeIngredient = new RecipeIngredient();
                                        recipeIngredient.Quantity = quantity;
                                        recipeIngredient.Ingredient = ingredientDB[0];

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
                            int recipeServings = ConsoleReader.getValidInt();
                            try
                            {
                                recipeService.CreateRecipeDB(recipeName, memberService.CurrentMember, recipeDescription, recipePreparationTime, recipeCookingTime, recipeInstructions, recipeTags, recipeServings, recipeIngredients);
                                Console.WriteLine("The new recipe is created!");
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine("One of the field contains invalid input! Therefore, the recipe isn't created: " + e);
                            }
                            ConsoleWriter.ClearWithEnter();
                    break;
                    case "Search Recipe":
                        bigAction = false;
                        do
                        {
                            Console.WriteLine("How do you want to search?");
                            userActions = new List<string>{"Recipe name", "Username", "Description", "Time", "Rating", "Serving", "Ingredient", "Tag", "Show All Recipes", "Show All Ingredients", "Exit"};
                            ConsoleWriter.DisplayOptions(userActions);
                            action = ConsoleReader.getValidStringFromOptions(userActions);
                            List<Recipe> recipelist = new List<Recipe>();
                            switch (action)
                            {
                                case "Recipe name":
                                    Console.WriteLine("Enter the recipe name");
                                    string input = ConsoleReader.getValidString();
                                    recipelist = recipeService.SearchByName(input);
                                    break;
                                case "Username":
                                    Console.WriteLine("Enter the user's name");
                                    string user = ConsoleReader.getValidString();
                                    recipelist = recipeService.SearchByUser(user);
                                    break;
                                case "Description":
                                    Console.WriteLine("Enter the description");
                                    string description = ConsoleReader.getValidString();
                                    recipelist = recipeService.SearchByDescription(description);
                                    break;
                                case "Time":
                                    Console.WriteLine("Enter the maximum time");
                                    int time = ConsoleReader.getValidInt();
                                    recipelist = recipeService.SearchByTime(time);
                                    break;
                                case "Rating":
                                    Console.WriteLine("Enter the minimum rating (1-5)");
                                    int byRating = ConsoleReader.getValidInt();
                                    recipelist = recipeService.SearchByRating(byRating);
                                    break;
                                case "Serving":
                                    Console.WriteLine("Enter the minimum servings (min 1)");
                                    int servings = ConsoleReader.getValidInt();
                                    recipelist = recipeService.SearchByServings(servings);
                                    break;
                                case "Ingredient":
                                    Console.WriteLine("Enter a list of ingredients, type 'done' when you have entered everything");
                                    List<string> inputIngredients = new List<string>();
                                    bool done = false;
                                    while (done == false)
                                    {
                                        string ingredient = ConsoleReader.getValidString();
                                        if (ingredient.Equals("done"))
                                        {
                                            done = true;
                                        }
                                        else
                                        {
                                            inputIngredients.Add(ingredient);
                                        }
                                    }

                                    Console.WriteLine("Do you want to search recipes with exact ingredients only?");
                                    userActions = new List<string>{"Yes", "No"};
                                    ConsoleWriter.DisplayOptions(userActions);
                                    action = ConsoleReader.getValidStringFromOptions(userActions);
                                    switch(action){
                                        case "Yes":
                                            recipelist = recipeService.SearchByExactIngredients(inputIngredients);
                                        break;
                                        case "No":
                                            recipelist = recipeService.SearchByIngredients(inputIngredients);
                                        break;
                                    }
                                break;
                                case "Tag":
                                    Console.WriteLine("Enter a list of tags, type 'done' when you have finished entering everything");
                                    List<Tag> tags = new List<Tag>();
                                    bool isTagsDone = false;
                                    while (isTagsDone == false)
                                    {
                                        string tag = ConsoleReader.getValidString();
                                        if (tag.Equals("done"))
                                        {
                                            isTagsDone = true;
                                        }
                                        else
                                        {
                                            tags.Add(new Tag(tag));
                                        }
                                    }

                                    recipelist = recipeService.SearchByTag(tags);
                                    break;
                                case "Show All Recipes":
                                    recipelist = recipeService.Recipes;
                                    break;
                                case "Show All Ingredients":
                                    List<Ingredient> ings = ingredientService.Ingredients;
                                    Console.WriteLine("------------- ALL INGREDIENTS-----------");
                                    foreach (Ingredient ing in ings)
                                    {
                                        Console.WriteLine("----------------------------------------");
                                        Console.WriteLine(ing);
                                    }
                                break;
                                case "Exit":
                                    bigAction = true;
                                 break;
                            }

                            if (bigAction == false)
                            {
                                foreach (Recipe recipe in recipelist)
                                {
                                    Console.WriteLine("-------------------");
                                    Console.WriteLine(recipe);
                                    memberService.CurrentMember.addSearchRecipe(recipe);
                                }
                                ConsoleWriter.ClearWithEnter();
                            } else
                            {
                            ConsoleWriter.ClearWithEnter();                                
                            }
                        } while (!bigAction);

                    break;
                    case "My Recipe(s) Modification":

                    break;
                    case "Account Modification":
                        userActions = new List<string>{"Change Password", "Delete My Account", "Exit"};
                        while(!bigAction){
                             ConsoleWriter.DisplayOptions(userActions);
                            action = ConsoleReader.getValidStringFromOptions(userActions);
                            switch(action){
                                case "Change Password":
                                    Console.WriteLine("Enter the new password!");
                                    string newPassword = ConsoleReader.getValidString();
                                    memberService.UpdatePasswordDb(newPassword);
                                break;
                                case "Delete My Account":
                                    Console.WriteLine("Are you sure? This cannot be undone.");
                                    userActions = new List<string>{"Yes", "No"};
                                    ConsoleWriter.DisplayOptions(userActions);
                                    action = ConsoleReader.getValidStringFromOptions(userActions);
                                    switch(action){
                                        case "Yes":
                                            memberService.DeleteMyAccountDb();
                                            ConsoleWriter.ClearWithEnter();
                                            exit = true;
                                        break;
                                        case "No":
                                            Console.WriteLine("You cancelled your account deletion!");
                                            ConsoleWriter.ClearWithEnter();
                                        break;
                                    }
                                break;
                                case "Exit":
                                    bigAction = true;
                                break;
                            }
                        }
                    break;
                    case "Modify/View Favorite Recipe List":
                        ///----------------------
                        ///MODIFY/VIEW YOUR FAVORITE RECIPE LIST SECTION
                        ///----------------------
                        ///
                        bigAction = false;
                        do
                        {
                            Console.Clear();
                            userActions = new List<string>{"Add a recipe to your favorite list", "Delete a recipe from your favorite list", "Show your favorite list", "Go back"};
                            ConsoleWriter.DisplayOptions(userActions);
                            action = ConsoleReader.getValidStringFromOptions(userActions);
                            switch (action)
                            {
                                case "Add a recipe to your favorite list":
                                    List<Recipe> listRecipes = recipeService.Recipes;
                                    List<string> listRecipeNames = new List<string>();
                                    foreach (Recipe recipe in listRecipes)
                                    {
                                        listRecipeNames.Add(recipe.Name);
                                    }
                                    ConsoleWriter.DisplayOptions(listRecipeNames);
                                    Console.WriteLine("Enter which recipe you would like to add to your favourites!");
                                    string nameSelected = ConsoleReader.getValidStringFromOptions(listRecipeNames);
                                    foreach (Recipe recipe in listRecipes)
                                    {
                                        if (nameSelected == recipe.Name)
                                        {
                                            try
                                            {
                                                memberService.AddFavRecipe(recipe);
                                            }
                                            catch (ArgumentException e)
                                            {
                                                Console.Clear();
                                                Console.WriteLine("This recipe is already in the favorite list! : " + e);
                                            }
                                        }
                                    }
                                break;
                                case "Delete a recipe from your favorite list":
                                    if (memberService.CurrentMember.FavoriteRecipes != null)
                                    {
                                        List<FavoriteRecipe> favoriteRecipes = memberService.CurrentMember.FavoriteRecipes;
                                        List<string> favoriteRecipesNames = new List<string>();
                                        foreach (FavoriteRecipe favRecipe in favoriteRecipes)
                                        {
                                            favoriteRecipesNames.Add(favRecipe.Recipe.Name);   
                                        }
                                        ConsoleWriter.DisplayOptions(favoriteRecipesNames);
                                        int recipePosition = ConsoleReader.getValidStringFromOptionsReturnPosition(favoriteRecipesNames);
                                        Console.WriteLine("------------------------");
                                        Console.WriteLine("Enter which recipe you would like to delete!");
                                        memberService.CurrentMember.RemoveFavorite(recipePosition);
                                        Console.Clear();
                                        Console.WriteLine("You have succesfully removed the recipe from your list!");
                                    }
                                    else
                                    {
                                        throw new ArgumentNullException("The currentMember favoriteRecipes field cannot be null!");
                                    }
                                break;
                                case "Show your favorite list":
                                    memberService.ListFavoriteRecipes();
                                break;
                                case "Go Back":
                                    bigAction = true;
                                break;
                            }
                            ConsoleWriter.ClearWithEnter();
                        } while(!bigAction);
                    break;
                    case "Exit and Log Out":
                        exit = true;
                    break;
                    }
                } while(exit != true);
            }
        }
    
        Console.WriteLine("Thank you for using AmHangry!");
    }
}







