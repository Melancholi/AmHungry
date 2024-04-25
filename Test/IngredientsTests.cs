// using Microsoft.EntityFrameworkCore;
// namespace Test;
// [TestClass]
// public class IngredientsTests
// {
//     [TestMethod]
//     public void TestIngredientConstructor()
//     {
//         //Test the ingredient constructor
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));

//     }
//     [TestMethod]
//     public void TestNameGetter()
//     {
//         //Test the name getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         Assert.AreEqual("banana", banana.Name);
//     }

//     [TestMethod]
//     public void TestNameSetter()
//     {
//         //Test the name setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         banana.Name = "newBanana";
//         Assert.AreEqual("newBanana", banana.Name);
//     }

//     [TestMethod]
//     public void TestCategoryGetter()
//     {
//         //Test the category getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         Assert.AreEqual("Fruit", banana.Category);

//     }

//     [TestMethod]
//     public void TestCategorySetter()
//     {
//         //Test the category setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         banana.Category = "NewFruit";
//         Assert.AreEqual("NewFruit", banana.Category);

//     }

//     [TestMethod]
//     public void TestProteinGetter()
//     {
//         //Test the protein getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         Assert.AreEqual(221, banana.Protein);
//     }

//     [TestMethod]
//     public void TestProteinSetter()
//     {
//         //Test the protein setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         banana.Protein = 2;
//         Assert.AreEqual(2, banana.Protein);
//     }

//     [TestMethod]
//     public void TestFatGetter()
//     {
//         //Test the Fat getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         Assert.AreEqual(133, banana.Fat);
//     }

//     [TestMethod]
//     public void TestFatSetter()
//     {
//         //Test the fat setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         banana.Fat = 20;
//         Assert.AreEqual(20, banana.Fat);
//     }

//     [TestMethod]
//     public void TestCarbsGetter()
//     {
//         //Test the Carbs getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         Assert.AreEqual(1000, banana.Carbs);
//     }

//     [TestMethod]
//     public void TestCarbsSetter()
//     {
//         //Test the Carbs setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 200, 1000, 50.0, new UnitEntity(Unit.Gram));
//         banana.Carbs = 199;
//         Assert.AreEqual(199, banana.Carbs);
//     }

//     [TestMethod]
//     public void TestAmountGetter()
//     {
//         //Test the Amount getter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         Assert.AreEqual(50, banana.Amount);

//     }

//     [TestMethod]
//     public void TestAmountSetter()
//     {
//         //Test the Amount setter
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 50.0, new UnitEntity(Unit.Gram));
//         banana.Amount = 20;
//         Assert.AreEqual(20, banana.Amount);
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestAmountFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, 1000, 0, new UnitEntity(Unit.Gram));
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestCarbsFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, 1000, -5, 20, new UnitEntity(Unit.Gram));
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestSugarFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 133, -5, 1000, 20, new UnitEntity(Unit.Gram));
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestFatsFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, -5, 1000, 1000, 20, new UnitEntity(Unit.Gram));
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestProtiensFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "Fruit", -5, 100, 1000, 1000, 20, new UnitEntity(Unit.Gram));
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestCategoryFieldExceptionNull()
//     {
//         //act
//         Ingredient banana = new Ingredient("banana", "", 221, 100, 1000, 1000, 20, new UnitEntity(Unit.Gram));
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestCostFieldExceptionNegative()
//     {
//         // Act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 100, -1000, 1000, 20, new UnitEntity(Unit.Gram));
//     }

//     [TestMethod]
//     public void TestCostFieldGetter()
//     {
//         // Arrange
//         double expectedCost = 100.00;

//         // Act
//         Ingredient banana = new Ingredient("banana", "Fruit", 221, 100, 100, expectedCost, 20, new UnitEntity(Unit.Gram));

//         // Assert
//         Assert.AreEqual(expectedCost, banana.Cost);
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentNullException))]
//     public void TestNameFieldExceptionNull()
//     {
//         //actni
//         Ingredient banana = new Ingredient("", "Fruit", 221, 100, 1000, 1000, 20, new UnitEntity(Unit.Gram));
//     }

//     [TestMethod]
//     public void UnitConversion_gramToKg()
//     {
//         //Arrange
//         Ingredient chicken = new Ingredient("Chicken Breast", "Meat", 25, 3, 0, 1, 500, new UnitEntity(Unit.Gram));

//         //Act
//         double kg = chicken.UnitConversion();

//         //Assert
//         Assert.AreEqual(0.5, kg);

//     }

//     [TestMethod]
//     public void UnitConversion_KgToGram()
//     {
//         //Arrange
//         Ingredient chicken = new Ingredient("Chicken Breast", "Meat", 25, 3, 0, 1, 0.5, new UnitEntity(Unit.Kilogram));

//         //Act
//         double grams = chicken.UnitConversion();

//         //Assert
//         Assert.AreEqual(500, grams);

//     }

//     [TestMethod]
//     public void UnitConversion_mlToLiter()
//     {
//         //Arrange
//         Ingredient milk = new Ingredient("Milk", "Diary", 5, 2, 2, 6, 350, new UnitEntity(Unit.Milliliter));

//         //Act
//         double liter = milk.UnitConversion();

//         //Assert
//         Assert.AreEqual(0.35, liter);

//     }

//     [TestMethod]
//     public void UnitConversion_LiterToMl()
//     {
//         //Arrange
//         Ingredient milk = new Ingredient("Milk", "Diary", 5, 2, 2, 6, 1.5, new UnitEntity(Unit.Liter));

//         //Act
//         double ml = milk.UnitConversion();

//         //Assert
//         Assert.AreEqual(1500, ml);

//     }
// }