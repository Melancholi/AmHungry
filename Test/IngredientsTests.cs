// namespace Test;

// [TestClass]
// public class IngredientsTests
// {
//     [TestMethod]
//     public void TestIngredientConstructor()
//     {
//         //Test the ingredient constructor
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");

//     }
//     [TestMethod]
//     public void TestNameGetter()
//     {
//         //Test the name getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         Assert.AreEqual("banana", banana.Name);
//     }

//     [TestMethod]
//     public void TestNameSetter()
//     {
//         //Test the name setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         banana.Name = "newBanana";
//         Assert.AreEqual("newBanana", banana.Name);
//     }

//     [TestMethod]
//     public void TestCategoryGetter()
//     {
//         //Test the category getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         Assert.AreEqual("Fruit", banana.Category);

//     }

//     [TestMethod]
//     public void TestCategorySetter()
//     {
//         //Test the category setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         banana.Category = "NewFruit";
//         Assert.AreEqual("NewFruit", banana.Category);

//     }

//     [TestMethod]
//     public void TestProteinGetter()
//     {
//         //Test the protein getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         Assert.AreEqual(221, banana.Protein);
//     }

//     [TestMethod]
//     public void TestProteinSetter()
//     {
//         //Test the protein setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         banana.Protein = 2;
//         Assert.AreEqual(2, banana.Protein);
//     }

//     [TestMethod]
//     public void TestFatGetter()
//     {
//         //Test the Fat getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         Assert.AreEqual(133, banana.Fat);
//     }

//     [TestMethod]
//     public void TestFatSetter()
//     {
//         //Test the fat setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         banana.Fat = 20;
//         Assert.AreEqual(20, banana.Fat);
//     }

//     [TestMethod]
//     public void TestCarbsGetter()
//     {
//         //Test the Carbs getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         Assert.AreEqual(1000, banana.Carbs);
//     }

//     [TestMethod]
//     public void TestCarbsSetter()
//     {
//         //Test the Carbs setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         banana.Carbs = 500;
//         Assert.AreEqual(500, banana.Carbs);
//     }

//     [TestMethod]
//     public void TestAmountGetter()
//     {
//         //Test the Amount getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50g");
//         Assert.AreEqual("50g", banana.Amount);

//     }

//     [TestMethod]
//     public void TestAmountSetter()
//     {
//         //Test the Amount setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "50grams");
//         banana.Amount = "1cup";
//         Assert.AreEqual("1cup", banana.Amount);
//     }
    
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestAmountFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, "");
//     }
    
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestCarbsFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, -5, "1cup");
//     }
    
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestSugarFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, -5, 1000, "1cup");
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestFatsFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, -5, 1000, 1000, "1cup");
//     }
    
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestProtiensFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", -5, 100, 1000, 1000, "1cup");
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestCategoryFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "", 221, 100, 1000, 1000, "1cup");
//     }
    
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestCostFieldExceptionNegative()
//     {
//         // Act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 100, -1000, 1000, "1cup");
//     }

//     [TestMethod]
//     public void TestCostFieldGetter()
//     {
//         // Arrange
//         double expectedCost = 100.00;

//         // Act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 100, 100, expectedCost, "1cup");

//         // Assert
//         Assert.AreEqual(expectedCost, banana.Cost);
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestNameFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("", "Fruit", 221, 100, 1000, 1000, "1cup");
//     }
// }