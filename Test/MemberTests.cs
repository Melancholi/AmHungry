// namespace Test;
// using UserNameSpace;
// [TestClass]
// public class UserTests
// {

//     [TestMethod]
//     public void TestGetUsername()
//     {
//         //Arrange
//         Member Mark = new("Mark", "test12");

//         //Act
//         string username = Mark.Username;

//         //Assert
//         Assert.AreEqual("Mark", username);
//     }

//     [TestMethod]
//     public void TestSetUsername()
//     {
//         //Arrange
//         Member Mark = new("Mark", "test12");

//         //Act
//         Mark.Username = "Daniel";

//         //Assert
//         Assert.AreEqual("Daniel", Mark.Username);
//     }

//     [TestMethod]
//     public void TestGetUsernameDescription()
//     {
//         //Arrange
//         Member Mark = new("Mark", "test12")
//         {
//             UserDescription = "Mark is a user that Joined in 2020, he likes mostly caribbean cuisine"
//         };

//         //Act
//         string userDescription = Mark.UserDescription;

//         //Assert
//         Assert.AreEqual("Mark is a user that Joined in 2020, he likes mostly caribbean cuisine", userDescription);
//     }

//     [TestMethod]
//     public void TestSetUsernameDescription()
//     {
//         //Arrange
//         Member Mark = new("Mark", "test12")
//         {
//             UserDescription = "Mark is a user that Joined in 2020, he likes mostly caribbean cuisine"
//         };

//         //Act
//         Mark.UserDescription = "New Description Of Mark";

//         //Assert
//         Assert.AreEqual("New Description Of Mark", Mark.UserDescription);
//     }

//     [TestMethod]
//     public void TestListFavorite()
//     {
//         //Test list favorites
//         //TODO
        
      

//     }

//     [TestMethod]
//     public void TestAddFavRecipe()
//     {
//         //Test adding favourite recipe
//         Member Mark = new("Mark", "test12");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredients = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50.0, Unit.Gram);
//         RecipeIngredient appleIngredient = new RecipeIngredient();
//         appleIngredient.Quantity = 10;
//         appleIngredient.Ingredient = apple;
//         ingredients.Add(appleIngredient);
//         List<string> instructions = new List<string> { "put in the oven" };
//         Recipe applepie = new Recipe("applepie", Mark, "A apple pie", 10, 10, instructions, tags, 1, ingredients);
//         //Recipe applepie2 = new Recipe("appledpie", Mark, "A 3apple pie", 14, 13, instructions, tags, 21, ingredients);

//         Mark.FavoriteRecipes = new List<Recipe> { applepie };

//         Assert.AreEqual(applepie, Mark.FavoriteRecipes[0]);
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentOutOfRangeException))]
//     public void TestDeleteOwnedRecipe_ThrowsOutOfRangeException()
//     {
//         //Test deleting a recipe
//         Member Mark = new("Mark", "test12");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredients = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50.0, Unit.Gram);
//         RecipeIngredient appleIngredient = new RecipeIngredient();
//         appleIngredient.Quantity = 10;
//         appleIngredient.Ingredient = apple;
//         ingredients.Add(appleIngredient);
//         List<string> instructions = new List<string> { "put in the oven" };
//         Recipe applepie = new Recipe("applepie", Mark, "A apple pie", 10, 10, instructions, tags, 1, ingredients);

//         Mark.OwnedRecipes = new List<Recipe> { applepie };

//         Mark.DeleteOwnedRecipe(0);

//         Assert.AreEqual(null, Mark.OwnedRecipes[0]);
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentOutOfRangeException))]
//     public void TestRemoveFavorite_ThrowsOutOfRangeException()
//     {
//         //Test removing favorite recipe
//         //Arrange
//         Member Mark = new("Mark", "test12");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredients = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50.0, Unit.Gram);
//         RecipeIngredient appleIngredient = new RecipeIngredient();
//         appleIngredient.Quantity = 10;
//         appleIngredient.Ingredient = apple;
//         ingredients.Add(appleIngredient);
//         List<string> instructions = new List<string> { "put in the oven" };
//         Recipe applepie = new Recipe("applepie", Mark, "A apple pie", 10, 10, instructions, tags, 1, ingredients);

//         //Act
//         Mark.FavoriteRecipes = new List<Recipe> { applepie };
//         Mark.RemoveFavorite(0);

//         //Assert
//         Assert.AreEqual(null, Mark.FavoriteRecipes[0]);
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException),
//     "Validation for username min 3ch    //acters failed")]
//     public void TestUserConstructor_Username_ThrowExecptionWhenLessThan3()
//     {
//         //Test the user constructor
//         Member Mark = new("Do", "test12");
//     }
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException),
//     "Validation for username max 20 ch    //acters failed")]
//     public void TestUserConstructor_Username_ThrowExecptionWhenMoreThan20()
//     {
//         //Test the user constructor
//         Member Mark = new("Noah Morgan-Paul Sebastian The Third", "test12");
//     }

//     [TestMethod]
//     public void TestUserConstructor_Password_HashingAlgorithmWorksOnInitialiazation_PasswordNotSameAsValueGivenInConstructor()
//     {
//         //Test the user constructor
//         Member Mark = new("Mark", "test12");

//         Assert.AreNotEqual("test12", Mark.Password);
//     }
//     [TestMethod]
//     public void TestMatchPassword_ReturnsTrue_SamePassword()
//     {
//         User Mark = new Member("Mark", "test12");
//         Assert.IsTrue(Mark.MatchPasswords("test12"));
//     }
// }