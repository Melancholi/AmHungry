// // // // using System.Data.Common;
// // // // using Microsoft.EntityFrameworkCore.Infrastructure;
// // // // using UserNameSpace;

// // RecipeContext recipeContext = new RecipeContext();  
// // ConsoleWriter consoleWriter = new ConsoleWriter();
// // MemberController mc = new MemberController(recipeContext);
// RecipeController rc = new RecipeController(recipeContext);
// // //create 
// // //mc.CreateMemberDB("Danny", "123456");
// // //read 
// // 
// // //mc.UpdateUserDescriptionDb("New Description on the database!");
// // Instruction instruction = new Instruction("Step 1: Cut the apples");
// // Instruction instruction2 = new Instruction("Step 2: Mix the apples with sugar");
// // List<Instruction> instructions = new List<Instruction>();
// // instructions.Add(instruction);  
// // instructions.Add(instruction2);
// // Tag tag = new Tag("Fruity");
// // List<Tag> tags = new List<Tag>();   
// // tags.Add(tag);
// RecipeContext recipeContext = new RecipeContext();  
// ConsoleWriter consoleWriter = new ConsoleWriter();
// MemberController mc = new MemberController(recipeContext);
// RecipeController rc = new RecipeController(recipeContext);
// // //create 
// // //mc.CreateMemberDB("Danny", "123456");
// // //read 
// RecipeContext recipeContext = new RecipeContext();  
// ConsoleWriter consoleWriter = new ConsoleWriter();
// MemberController mc = new MemberController(recipeContext);
// RecipeController rc = new RecipeController(recipeContext);
// // //create 
// // //mc.CreateMemberDB("Danny", "123456");
// // //read 

//mc.UpdateUserDescriptionDb("New Description on the database!");
// Instruction instruction = new Instruction("Step 1: Cut the apples");
// Instruction instruction2 = new Instruction("Step 2: Mix the apples with sugar");
// List<Instruction> instructions = new List<Instruction>();
// instructions.Add(instruction);  
// instructions.Add(instruction2);
// Tag tag = new Tag("Fruity");
// List<Tag> tags = new List<Tag>();   
// tags.Add(tag);
// // //mc.UpdateUserDescriptionDb("New Description on the database!");
// // Instruction instruction = new Instruction("Step 1: Cut the apples");
// // Instruction instruction2 = new Instruction("Step 2: Mix the apples with sugar");
// // List<Instruction> instructions = new List<Instruction>();
// // instructions.Add(instruction);  
// // instructions.Add(instruction2);
// // Tag tag = new Tag("Fruity");
// // List<Tag> tags = new List<Tag>();   
// // tags.Add(tag);


// mc.CurrentMember = mc.GetMember("Danny");
// RecipeIngredient recipeIngredient = new RecipeIngredient();
// UnitEntity unitEntity = new UnitEntity(Unit.Gram);
// Ingredient apple = new Ingredient("Apple","fruit", 10,10,10,1,1,unitEntity);

// recipeIngredient.Quantity = 10;
// recipeIngredient.Ingredient = apple;    

// List<RecipeIngredient> recipeIngredients = new List<RecipeIngredient>();
// recipeIngredients.Add(recipeIngredient);
// mc.CurrentMember.OwnedRecipes = new List<Recipe>();

// rc.CreateRecipeDB("ApplePie", mc.CurrentMember, "A hot apple pie", 20, 20,instructions, tags,5,recipeIngredients);


// // //mc.Members = recipeContext.Members.ToList();
// // //Console.WriteLine(mc.VerifyLoginDB("Danny", "123456")); 
// // //Console.WriteLine(mc.VerifyLoginDB("Danny", "NewPassword"));
// //mc.Members = recipeContext.Members.ToList();
// //Console.WriteLine(mc.VerifyLoginDB("Danny", "123456")); 
// //Console.WriteLine(mc.VerifyLoginDB("Danny", "NewPassword"));



// // //mc.CurrentMember = mc.GetMember("Danny");
// // //mc.CurrentMember.FavoriteRecipes = new List<FavoriteRecipe>();
// // // mc.(rc.SearchByExactName("ApplePie"));  
// // //Console.WriteLine(rc.SearchByExactName("ApplePie")); 
// // Console.WriteLine(mc.CurrentMember.ListRecentSearches());  
// // //Console.WriteLine(mc.CurrentMember.FavoriteRecipes[0].Recipe.Name);  
// // //Console.WriteLine("Successful");
// //mc.CurrentMember = mc.GetMember("Danny");
// //mc.CurrentMember.FavoriteRecipes = new List<FavoriteRecipe>();
// // mc.(rc.SearchByExactName("ApplePie"));  
// //Console.WriteLine(rc.SearchByExactName("ApplePie")); 
// Console.WriteLine(mc.CurrentMember.ListRecentSearches());  
// //Console.WriteLine(mc.CurrentMember.FavoriteRecipes[0].Recipe.Name);  
// //Console.WriteLine("Successful");
