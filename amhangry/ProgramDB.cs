using System.Buffers;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserNameSpace;

public class ProgramDB
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to AmHangry!");

        RecipeContext db = new RecipeContext();
        ConsoleWriter cw = new ConsoleWriter();
        MemberController memberService = new MemberController(db);
        Console.WriteLine("??");
        IngredientController ingredientService = new IngredientController(db);
        RecipeController recipeService = new RecipeController(db);

        // List<Recipe> Recipes = db.Recipes.ToList<Recipe>();
        // Console.WriteLine(Recipes.Count);
        //memberService.CreateMemberDB("Tommy","aaaaaa");
        Member danny = memberService.GetMember("Tommy");

        Instruction instruction = new Instruction("Step a");
        List<Instruction> instructions = new List<Instruction> { instruction };
        List<Instruction> instructions2 = new List<Instruction> { new Instruction("Step B"), new Instruction("Step C") };
        List<Tag> tags = new List<Tag> { new Tag("Easy"), new Tag("Healthy"),new Tag("Test") };
        List<Tag> tags2 = new List<Tag> { new Tag("Test3"), new Tag("Test4") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        Ingredient ingredient2 = new Ingredient("Chips", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
       // ingredientService.CreateIngredientDB(ingredient);
       // ingredientService.CreateIngredientDB(ingredient2);
       // Ingredient existIngredient = ingredientService.SearchByExactNameDB("Chips")[0];
        //Ingredient existIngredient2 = ingredientService.SearchByExactNameDB("tomato")[0];
        //Console.WriteLine(existIngredient);
       // recipeIngredient.Ingredient = existIngredient;
        //recipeIngredient.Quantity = 1;
        List<RecipeIngredient> rList = new List<RecipeIngredient> { recipeIngredient };
        RecipeIngredient recipeIngredient2 = new RecipeIngredient();
        //recipeIngredient2.Ingredient = existIngredient2;
        recipeIngredient2.Quantity = 1;
        List<RecipeIngredient> rList2 = new List<RecipeIngredient> { recipeIngredient,recipeIngredient2 };


        // Recipe recipe = new Recipe("Slush",member,"banana",10,10,instructions,tags,1,rList);
        // Console.WriteLine(recipe.Ratings);

        // List<Recipe> a = recipeService.Recipes;
        // Console.WriteLine(a.Count());
        //ADDING

        recipeService.CreateRecipeDB("yyyyyyyyyyyyyy", danny, "dadwawa", 10, 10, instructions, tags, 1, rList2);

        // List<String> s = new List<String>();
        // s.Add("tomato");
        
        List<Recipe> listDB = recipeService.SearchByName("Cake");

        // Recipe listDB = recipeService.SearchByExactName("Slush");
         recipeService.SetCurrentRecipe(listDB[0]);
         recipeService.DeleteRatingRecipeDB(danny.Username);
        // Console.WriteLine(listDB);

         foreach (Recipe a in listDB)
         {
             Console.WriteLine(a);
         }

        // recipeService.SetCurrentRecipe(listDB[1]);
        // recipeService.UpdateCookingTimeDB(30);


        // recipeService.UpdateRecipeIngredientsDB(rList2);
        // foreach (Recipe a in listDB)
        // {
        //     Console.WriteLine(a);
        // }
        // recipeService.CreateRecipeDB("ddddddddddddddd", member, "what", 10, 10, instructions, tags, 1, rList);
        // a = recipeService.Recipes;
        // foreach (Recipe x in a)
        // {
        //     Console.WriteLine(x);
        // }

        // Ingredient ingredient2 = new Ingredient("spinach", "food", 7, 7, 7, 7, 1, unit);
        // RecipeIngredient recipeIngredient2 = new RecipeIngredient();
        // recipeIngredient.Ingredient = ingredient2;
        // recipeIngredient.Quantity = 2;
        // List<RecipeIngredient> rList2 = new List<RecipeIngredient> { recipeIngredient2 };

        // recipeService.DeleteRecipeDB(a[1]);

        //UnitEntity myUnit = new UnitEntity(Unit.Gram);

        //UnitEntity existing  = ingredientService.GetUnitByName(Unit.Gram);

        // List<UnitEntity> unitEntities = new List<UnitEntity>{
        //     new UnitEntity(Unit.Gram),
        //     new UnitEntity(Unit.Kilogram),
        //     new UnitEntity(Unit.Liter),
        //     new UnitEntity(Unit.Milliliter)
        // };
        // foreach(UnitEntity unit in unitEntities){

        // }
        //    Console.WriteLine(existing.UnitEntityId);

        //     //UnitEntity myUnit = new UnitEntity(Unit.Kilogram);
        //    // ingredientService.CreateUnitDB(myUnit);
        //     ingredientService.CreateIngredientDB(new Ingredient("Avocado", "Grains", 5, 2, 0, 20, 200, existing));
    }
}
// List<Ingredient> ingredients = new List<Ingredient>{
//     new Ingredient("Flour", "Grains", 5, 2, 0, 20, 200, myunit),
//     new Ingredient("Eggs", "Dairy", 6, 5, 1, 3, 100, myunit),
//     new Ingredient("Tomatoes", "Vegetables", 1, 0, 2, 3, 150, myunit),
//     new Ingredient("Chicken Breast", "Meat", 25, 3, 0, 10, 150, myunit),
//     new Ingredient("Rice", "Grains", 4, 1, 0, 20, 150, myunit),
//     new Ingredient("Spinach", "Vegetables", 2, 0, 1, 2, 100, myunit),
//     new Ingredient("Milk", "Dairy", 3, 2, 4, 5, 200, myunit),
// };
// foreach(Ingredient ingredient in ingredients){

// }

//         string action;
//         List<string> userActions;
//         userActions = new List<string>{"Create An Account", "Log in", "Exit"};
//         ConsoleWriter.DisplayOptions(userActions);
//         action = ConsoleReader.getValidStringFromOptions(userActions);
//         bool exit;

//         switch(action){
//             case "Create An Account":
//                 Console.WriteLine("Enter your new username!");
//                 string username = ConsoleReader.getValidString();
//                 Console.WriteLine("Enter your new password!");
//                 string password = ConsoleReader.getValidString();
//                 memberService.CreateMemberDB(username, password);
//             break;
//             case "Log in":
//                 Console.WriteLine("Enter your username!");
//                 string loginUsername = ConsoleReader.getValidString();
//                 Console.WriteLine("Enter your password!");
//                 string loginPassword = ConsoleReader.getValidString();
//                 bool login = memberService.VerifyLoginDB(loginUsername, loginPassword);
//                 if(login){
//                     Console.WriteLine("You have logged in successfully!");
//                     // Set the current member to be the one logging in.
//                 } else{
//                     Console.WriteLine("Failed to log in!");
//                 }
//             break;
//             case "Exit":
//             break;
//         }

//         exit = false;
//         do{
//             Console.Clear();
//             Console.WriteLine("What would you like to do today?");
//             userActions = new List<string>{"Create Recipe", "Search Recipe", "Exit and Log Out"};
//             ConsoleWriter.DisplayOptions(userActions);
//             action = ConsoleReader.getValidStringFromOptions(userActions);
//             switch (action){
//             case "Create Recipe":
//                 Console.WriteLine("Enter the name of the recipe");
//                     string recipeName = ConsoleReader.getValidString();

//                     Console.WriteLine("Enter a short description of your recipe");
//                     string recipeDescription = ConsoleReader.getValidString();

//                     Console.WriteLine("Enter the duration of preparation time in mins");
//                     double recipePreparationTime = ConsoleReader.getValidInt();

//                     Console.WriteLine("Enter the duration of cooking time in mins");
//                     double recipeCookingTime = ConsoleReader.getValidInt();

//                     Console.WriteLine("How many steps of instruction does your recipe have ?");
//                     int steps = ConsoleReader.getValidInt();
//                     List<Instruction> recipeInstructions = new List<Instruction>();

//                     for (int i = 0; i < steps; i++)
//                     {
//                         Console.WriteLine("Enter step " + (i + 1) + "'s instruction");
//                         string instruction = ConsoleReader.getValidString();
//                         recipeInstructions.Add(new Instruction(instruction));
//                     }

//                     Console.WriteLine("How many tags does your recipe have ?");
//                     int qtyTags = ConsoleReader.getValidInt();
//                     List<Tag> recipeTags = new List<Tag>();

//                     for (int i = 0; i < qtyTags; i++)
//                     {
//                         Console.WriteLine("Enter tag #" + (i + 1));
//                         string tag = ConsoleReader.getValidString();
//                         recipeTags.Add(new Tag(tag));
//                     }

//                     List<RecipeIngredient> recipeIngredients = new List<RecipeIngredient>();
//                     Console.WriteLine("How many ingredients does your recipe need ?");
//                     int qty = ConsoleReader.getValidInt();

//                     for (int i = 0; i < qty; i++)
//                     {
//                         bool valid = false;
//                         while (!valid)
//                         {
//                             Console.WriteLine("Enter ingredient #" + (i + 1));
//                             string ingredient = ConsoleReader.getValidString();
//                             List<Ingredient> ingredientDB = ingredientService.SearchByExactNameDB(ingredient); //
//                             if (ingredientDB.Count() != 0)
//                             {
//                                 Console.WriteLine("Enter the quantity in " + ingredientDB[0].UnitEntity.ToString());
//                                 int quantity = ConsoleReader.getValidInt();

//                                 RecipeIngredient recipeIngredient = new RecipeIngredient();
//                                 recipeIngredient.Quantity = quantity;
//                                 recipeIngredient.Ingredient = ingredientDB[0];

//                                 recipeIngredients.Add(recipeIngredient);
//                                 valid = true;
//                             }
//                             else
//                             {
//                                 Console.WriteLine("This ingredient name doesnt exist in the db");
//                             }
//                         }
//                     }

//                     Console.WriteLine("Enter the amount of servings");
//                     int recipeServings = ConsoleReader.getValidInt();
//                     try
//                     {
//                         recipeService.CreateRecipeDB(recipeName, memberService.CurrentMember, recipeDescription, recipePreparationTime, recipeCookingTime, recipeInstructions, recipeTags, recipeServings, recipeIngredients);
//                         Console.WriteLine("The new recipe is created!");
//                     }
//                     catch (Exception e)
//                     {
//                         Console.WriteLine("One of the field contains invalid input! Therefore, the recipe isn't created: " + e);
//                     }
//                     ConsoleWriter.ClearWithEnter();
//             break;
//             case "Search Recipe":
//                 Console.WriteLine("Enter the user ID of the person you want to see their recipe(s).");
//                 int userId = ConsoleReader.getValidInt();
//                 List<Recipe> userRecipes = recipeService.SearchByUserDB(userId);
//                 Console.WriteLine(userRecipes.Count);
//                 foreach(Recipe recipe in userRecipes){
//                     Console.WriteLine(recipe);
//                 }
//                 ConsoleWriter.ClearWithEnter();
//             break;
//             case "Exit and Log Out":
//                 exit = true;
//             break;
//             }
//         } while(exit != true);
//     }
// }







