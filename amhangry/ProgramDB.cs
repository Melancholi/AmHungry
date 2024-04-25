public class ProgramDB{
    static void Main(string[] args){
        Console.WriteLine("Welcome to AmHangry!");

        RecipeContext db = new RecipeContext();
        ConsoleWriter writer = new ConsoleWriter();
        MemberController memberService = new MemberController(db, writer);
        IngredientController ingredientService = new IngredientController(db);
        RecipeController recipeService = new RecipeController(db);
        //UnitEntity myUnit = new UnitEntity(Unit.Gram);

       // UnitEntity existing  = ingredientService.GetUnitByName(Unit.Gram);

        // List<UnitEntity> unitEntities = new List<UnitEntity>{
        //     new UnitEntity(Unit.Gram),
        //     new UnitEntity(Unit.Kilogram),
        //     new UnitEntity(Unit.Milliliter),
        //     new UnitEntity(Unit.Liter),
        // };

        // foreach(UnitEntity myUnit in unitEntities){
        //     ingredientService.CreateUnitDB(myUnit);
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
                    userActions = new List<string>{"Create Recipe", "Search Recipe", "Account Modification", "Exit and Log Out"};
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
                        Console.WriteLine("Enter the user ID of the person you want to see their recipe(s).");
                        int userId = ConsoleReader.getValidInt();
                        List<Recipe> userRecipes = recipeService.SearchByUser(userId);
                        Console.WriteLine(userRecipes.Count);
                        foreach(Recipe recipe in userRecipes){
                            Console.WriteLine(recipe);
                        }
                        ConsoleWriter.ClearWithEnter();
                    break;
                    case "Account Modification":
                        userActions = new List<string>{"Change Password", "Delete My Account", "Exit"};
                        while(!bigAction){
                             ConsoleWriter.DisplayOptions(userActions);
                            action = ConsoleReader.getValidStringFromOptions(userActions);
                            switch(action){
                                case "Change Password":
                                break;
                                case "Delete My Account":
                                break;
                                case "Exit":
                                    bigAction = true;
                                break;
                            }
                        }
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







