// namespace Test;
// using UserNameSpace;
// [TestClass]
// public class RecipeTests
// {
//     //SKELETON for TESTING RECIPES
//     // [TestMethod]
//     // [ExpectedException(typeof(ArgumentException))]
//     // public void TestExceptionSkelton()
//     // {
//     //     //test setter
//     //     //arrange 
//     //     User Danny = new User("danny", "no password");
//     //     List<string> tags = new List<string> { "desert", "hot" };
//     //     List<Ingredient> ingredients = new List<Ingredient>();
//     //     Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, "50grams");
//     //     ingredients.Add(apple);
//     //     List<string> instructions = new List<string> { "put in the oven" };

//     //     //act
//     //     Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, ingredients, 1);


//     // }



//     [TestMethod]
//     public void TestOwnerGetter()
//     {
//         //Test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//         //assert
//         Assert.AreEqual(Danny, applepie.Owner);
//     }

//     [TestMethod]
//     public void TestOwnerSetter()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);
//         Member Kevin = new Member("Kevin", "no password");
//         applepie.Owner = Kevin;

//         //assert
//         Assert.AreEqual(Kevin, applepie.Owner);
//     }

//     [TestMethod]
//     public void TestDescrptionGetter()
//     {
//         //test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//         //assert
//         Assert.AreEqual("A apple pie", applepie.Description);
//     }

//     [TestMethod]
//     public void TestDescriptionSetter()
//     {
//         //test setter
//         //arrange 
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);
//         applepie.Description = "A lovely apple pie";

//         //assert
//         Assert.AreEqual("A lovely apple pie", applepie.Description);
//     }

//     [TestMethod]
//     public void TestPreparationTimeGetter()
//     {
//         //test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//         //assert
//         Assert.AreEqual(10, applepie.PreparationTime);
//     }

//     [TestMethod]
//     public void TestPreparationTimeSetter()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);
//         applepie.PreparationTime = 11;

//         //assert
//         Assert.AreEqual(11, applepie.PreparationTime);
//     }

//     [TestMethod]
//     public void TestCookingTimeGetter()
//     {
//         //test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//         //assert
//         Assert.AreEqual(10, applepie.CookingTime);
//     }

//     [TestMethod]
//     public void TestCookingTimeSetter()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);
//         applepie.CookingTime = 12;

//         //assert
//         Assert.AreEqual(12, applepie.CookingTime);
//     }

//     [TestMethod]
//     public void TestTotalTimeGetter()
//     {
//         //test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//         //assert
//         Assert.AreEqual(20, applepie.TotalTime);
//     }

//     [TestMethod]
//     public void TestInstructionGetter()
//     {
//         //test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//         //assert
//         Assert.AreEqual("put in the oven", applepie.Instructions[0]);
//     }

//     [TestMethod]
//     public void TestInstructionSetter()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);
//         applepie.Description = "put in the oven at 420f";

//         //act
//         Assert.AreEqual("put in the oven at 420f", applepie.Description);
//     }

//     [TestMethod]
//     public void TestRatingsAverage()
//     {
//         //test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1,ingredientsList);
//         applepie.RateRecipe("Tommy", 5);
//         applepie.RateRecipe("Thiha", 1);

//         //assert
//         Assert.AreEqual(3, applepie.Ratings);
//     }

//     [TestMethod]
//     public void TestRatingsAverage_withUpdatedRating()
//     {
//         //test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1,ingredientsList);
//         applepie.RateRecipe("Tommy", 5);
//         applepie.RateRecipe("Thiha", 1);
//         applepie.RateRecipe("Thiha", 4);

//         //assert
//         Assert.AreEqual(4.5, applepie.Ratings);
//     }
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestRatingsExceptionOverTheRatingLimit()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1,ingredientsList);
//         applepie.RateRecipe("Tommy", 7);
//         //assert
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestRatingsExceptionWithSelfRating()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1,ingredientsList);
//         applepie.RateRecipe(Danny.Username, 5);
//         //assert
//     }
//     [TestMethod]
//     public void TestTagsGetter()
//     {
//         //test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//         //assert
//         Assert.AreEqual("desert", applepie.Tags[0]);
//     }

//     [TestMethod]
//     public void TestTagsSetter()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);
//         applepie.Tags[0] = "applestag";

//         //assert
//         Assert.AreEqual("applestag", applepie.Tags[0]);
//     }

//     [TestMethod]
//     public void TestIngredientsGetter()
//     {
//         //test getter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//         //assert
//         Assert.AreEqual(applerecipe, applepie.RecipeIngredients[0]);
//     }

//     [TestMethod]
//     public void TestIngredientsSetter()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);
//         List<Ingredient> newIngredientsList = new List<Ingredient>();
//         Ingredient orange = new Ingredient("orange", "fruit", 1, 2, 3, 4, 1, Unit.Gram);
//         applepie.RecipeIngredients[0].Ingredient = orange;

//         //assert
//         Assert.AreEqual(applepie.RecipeIngredients[0].Ingredient, orange);
//     }

//     [TestMethod]
//     public void TestRecipeConstructor()
//     {
//         //Test the constructor here.
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);
//     }

//     [TestMethod]
//     public void ClearRatingList_clear()
//     {
//         //Arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);
//         applepie.RateRecipe("Tommy",4);
//         applepie.RateRecipe("Danny",3);
//         applepie.RateRecipe("Thiha",5);
//         applepie.RateRecipe("Youri",2);
        
//         //act
//         applepie.ClearRatingList();

//         //Assert
//         Assert.AreEqual(1,applepie.Ratings);


//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionNameForRecipe()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//     }
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionEmptyDescription()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "", 10, 10, instructions, tags, 1, ingredientsList);

//     }
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionInvalidPrepTime()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", -1, 10, instructions, tags, 1, ingredientsList);

//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionInvalidCookingTime()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, -1, instructions, tags, 1, ingredientsList);


//     }
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionEmptyInstruction()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string>();

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);


//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionInstructionTooShort()
//     {
//         //test setter
//         //arrange 
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "pu" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);


//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionTagsInvalid()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string>();
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);


//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionTagsTooLong()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "TagssssssssssssssssssTooooooooooooLongnnngngngngngngngngngngngngn" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);

//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionEmptyIngredientsList()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string>();
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1, ingredientsList);


//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionServingsInvalid()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string>();
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, -1, ingredientsList);


//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionRatingTooLow()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1,ingredientsList);
//         applepie.RateRecipe("Tommy",-1);
      
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestExceptionRatingByCreator()
//     {
//         //test setter
//         //arrange
//         Member Danny = new Member("danny", "no password");
//         List<string> tags = new List<string> { "desert", "hot" };
//         List<RecipeIngredient> ingredientsList = new List<RecipeIngredient>();
//         Ingredient apple = new Ingredient("apple", "Fruit", 221, 133, 1000, 1000, 50, Unit.Gram);
//         RecipeIngredient applerecipe = new RecipeIngredient();
//         applerecipe.Ingredient = apple;
//         applerecipe.Quantity = 1;
//         ingredientsList.Add(applerecipe);
//         List<string> instructions = new List<string> { "put in the oven" };

//         //act
//         Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions, tags, 1,ingredientsList);
//         applepie.RateRecipe("danny",1);

//     }



// }