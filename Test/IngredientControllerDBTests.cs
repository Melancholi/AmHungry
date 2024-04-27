// using System.Numerics;
// using System.Security.Cryptography.X509Certificates;
// using Microsoft.EntityFrameworkCore;

// namespace Test;

// [TestClass]
// public class IngredientControllerDBTests
// {

//     //HELPER METHODS
    
//     /// <summary>
//     /// Does the setup process of the mockSet based off the QueriedList given
//     /// </summary>
//     /// <returns>
//     /// returns the setup mockSet
//     /// </returns>
//     private Mock<DbSet<Ingredient>> setUpMockSet(IQueryable<Ingredient> dataSet){
//         var mockSet = new Mock<DbSet<Ingredient>>();
//         mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
//         mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
//         mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
//         mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());
//         return mockSet;
//     }   
//     /// <summary>
//     /// Does the setup process of the mockContext based off the mockSet given
//     /// </summary>
//     /// <returns>
//     /// returns the setup mockContext
//     /// </returns>
//     private Mock<RecipeContext> setUpMockContext(Mock<DbSet<Ingredient>> mockSet){
//         var mockContext = new Mock<RecipeContext>();
//         mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
//         return mockContext;
//     }

//     //Tests
//     [TestMethod]
//     public void TestCreatingIngredient_AddedToDB_Once_Success(){
//         //Arrange
//         var dataSet = new List<Ingredient>().AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
        
//         //Act
//         UnitEntity unit = new UnitEntity(Unit.Gram);
//         Ingredient ingredient = new Ingredient("apple","fruit",1,2,3,4.50,2, new UnitEntity(Unit.Gram));
//         mockService.CreateIngredientDB(ingredient);

//         //Assert
//         mockSet.Verify(m => m.Add(It.IsAny<Ingredient>()), Times.Once());
//         mockContext.Verify(m => m.SaveChanges(), Times.Once());
//     }
//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void TestCreatingIngredient_FailsWhenIngredientExists()
//     {
//         // Arrange
//         var existingIngredient = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>{existingIngredient}.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         // Act
//         UnitEntity unit = new UnitEntity(Unit.Gram);
//         Ingredient newIngredient = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));

//         mockService.CreateIngredientDB(newIngredient);
//     }

//     [TestMethod]
//     public void CreateUnitDB_UnitDoesNotExist_ShouldAddUnitToDatabase()
//     {
//         // Arrange
//         var dataSet = new List<UnitEntity>().AsQueryable();
//         var mockSet = new Mock<DbSet<UnitEntity>>();
//         mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.Provider).Returns(dataSet.Provider);
//         mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.Expression).Returns(dataSet.Expression);
//         mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
//         mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());
//         var mockContext = new Mock<RecipeContext>();
//         mockContext.Setup(m => m.UnitEntities).Returns(mockSet.Object);
//         var mockService = new IngredientController(mockContext.Object);
        

//         // Act
//         var unitToAdd = new UnitEntity(Unit.Gram);
//         mockService.CreateUnitDB(unitToAdd);

//         // Assert
//         mockSet.Verify(m => m.Add(It.IsAny<UnitEntity>()), Times.Once());
//         mockContext.Verify(m => m.SaveChanges(), Times.Once());
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void CreateUnitDB_UnitExists_ShouldThrowArgumentException()
//     {
//         // Arrange
//         var existingUnit = new UnitEntity(Unit.Gram);
//         var dataSet = new List<UnitEntity>{ existingUnit }.AsQueryable();
//         var mockSet = new Mock<DbSet<UnitEntity>>();
//         mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.Provider).Returns(dataSet.Provider);
//         mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.Expression).Returns(dataSet.Expression);
//         mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
//         mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());
//         var mockContext = new Mock<RecipeContext>();
//         mockContext.Setup(m => m.UnitEntities).Returns(mockSet.Object);
//         var mockService = new IngredientController(mockContext.Object);

//         // Act and Assert
//         var unitToAdd = new UnitEntity(Unit.Gram);
//         mockService.CreateUnitDB(unitToAdd);
//     }

//     [TestMethod]
//     public void DeleteIngredientDb_IngredientExists_DeleteIngredientFromDatabase()
//     {
//         // Arrange
//         var existingIngredient = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>{ existingIngredient }.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
//         // Act
//         mockService.DeleteIngredientDb(existingIngredient);

//         // Assert
//         mockSet.Verify(m => m.Remove(existingIngredient), Times.Once());
//         mockContext.Verify(m => m.SaveChanges(), Times.Once());
//     }

//     [TestMethod]
//     [ExpectedException(typeof(ArgumentException))]
//     public void DeleteIngredientDb_IngredientDoesNotExist_ThrowArgumentException()
//     {
//         // Arrange
//         var nonExistingIngredient = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>().AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         // Act and Assert
//         mockService.DeleteIngredientDb(nonExistingIngredient);
//     }

//     [TestMethod]
//     public void TestUpdateIngredientProteinDb_Success(){

//         //Arrange
//         Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>{ingredientToUpdate}.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
//         //Act
//         mockService.SetCurrentIngredient(ingredientToUpdate);
//         mockService.UpdateIngredientProteinDb(10);

//         //Assert
//         //this is twice because I had to also create the column in the database
//         mockContext.Verify(m => m.SaveChanges(), Times.Exactly(1));
//         var dbIngredient = mockContext.Object.Ingredients.Where(i => i.Protein == 10).FirstOrDefault();
//         Assert.IsNotNull(dbIngredient);
//     }
//     [TestMethod]
//     public void TestUpdateIngredientFatDb_Success(){

//         //Arrange
//         Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>{ingredientToUpdate}.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
//         //Act
//         mockService.SetCurrentIngredient(ingredientToUpdate);
//         mockService.UpdateIngredientFatDb(10);

//         //Assert
//         //this is twice because I had to also create the column in the database
//         mockContext.Verify(m => m.SaveChanges(), Times.Exactly(1));
//         var dbIngredient = mockContext.Object.Ingredients.Where(i => i.Fat == 10).FirstOrDefault();
//         Assert.IsNotNull(dbIngredient);
//     }
//     [TestMethod]
//     public void TestUpdateIngredientCarbsDb_Success(){

//         //Arrange
//         Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>{ingredientToUpdate}.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
//         //Act
//         mockService.SetCurrentIngredient(ingredientToUpdate);
//         mockService.UpdateIngredientCarbsDb(10);

//         //Assert
//         //this is twice because I had to also create the column in the database
//         mockContext.Verify(m => m.SaveChanges(), Times.Exactly(1));
//         var dbIngredient = mockContext.Object.Ingredients.Where(i => i.Carbs == 10).FirstOrDefault();
//         Assert.IsNotNull(dbIngredient);
//     }
//     [TestMethod]
//     public void TestUpdateIngredientCostDb_Success(){

//         //Arrange
//         Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>{ingredientToUpdate}.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
//         //Act
//         mockService.SetCurrentIngredient(ingredientToUpdate);
//         mockService.UpdateIngredientCostDb(10);

//         //Assert
//         //this is twice because I had to also create the column in the database
//         mockContext.Verify(m => m.SaveChanges(), Times.Exactly(1));
//         var dbIngredient = mockContext.Object.Ingredients.Where(i => i.Cost == 10).FirstOrDefault();
//         Assert.IsNotNull(dbIngredient);
//     }
//     [TestMethod]
//     public void TestUpdateIngredientAmountDb_Success(){

//         //Arrange
//         Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>{ingredientToUpdate}.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
//         //Act
//         mockService.SetCurrentIngredient(ingredientToUpdate);
//         mockService.UpdateIngredientAmountDb(10);

//         //Assert
//         //this is twice because I had to also create the column in the database
//         mockContext.Verify(m => m.SaveChanges(), Times.Exactly(1));
//         var dbIngredient = mockContext.Object.Ingredients.Where(i => i.Amount == 10).FirstOrDefault();
//         Assert.IsNotNull(dbIngredient);
//     }
//     [TestMethod]
//     public void TestUpdateIngredientCategoryDb_Success(){

//         //Arrange
//         Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>{ingredientToUpdate}.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
//         //Act
//         mockService.SetCurrentIngredient(ingredientToUpdate);
//         mockService.UpdateIngredientCategoryDb("Meat");

//         //Assert
//         //this is twice because I had to also create the column in the database
//         mockContext.Verify(m => m.SaveChanges(), Times.Exactly(1));
//         var dbIngredient = mockContext.Object.Ingredients.Where(i => i.Category.Equals("meat",StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
//         Assert.IsNotNull(dbIngredient);
//     }
//     [TestMethod]
//     public void TestUpdateIngredientNameDb_Success(){

//         //Arrange
//         Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         var dataSet = new List<Ingredient>{ingredientToUpdate}.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
        
//         //Act
//         mockService.SetCurrentIngredient(ingredientToUpdate);
//         mockService.UpdateIngredientNameDb("pear");

//         //Assert
//         mockContext.Verify(m => m.SaveChanges(), Times.Exactly(1));
//         var dbIngredient = mockContext.Object.Ingredients.Where(i => i.Name.Equals("pear")).FirstOrDefault();
//         Assert.IsNotNull(dbIngredient);
//     }
//     [TestMethod]
//     public void TestUpdateIngredientUnitDb_Success(){

//         //Arrange
//         var dataSet = new List<Ingredient>().AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);
//         Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
//         //Act
//         mockService.CreateIngredientDB(ingredientToUpdate);
//         mockService.SetCurrentIngredient(ingredientToUpdate);
//         mockService.UpdateIngredientUnitDb(new UnitEntity(Unit.Kilogram));

//         //Assert
//         //this is twice because I had to also create the column in the database
//         mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
//     }

//     [TestMethod]
//     public void TestSearchbyAmountDb_Returns2Items_UnderOrEqual100(){
        
//         //Arrange
//         var dataSet = new List<Ingredient>
//         {
//             new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 50, new UnitEntity(Unit.Gram)),
//             new Ingredient("pear", "fruit", 1, 2, 3, 4.50, 100, new UnitEntity(Unit.Gram)),
//             new Ingredient("orange", "fruit", 1, 2, 3, 4.50, 200, new UnitEntity(Unit.Gram)),
//         }.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         //Act
//         var result = mockService.SearchByAmountDb(100);

//         //Assert
//         Assert.AreEqual(2,result.Count);
//         Assert.IsTrue(result.Any(i => i.Name.Equals("apple")));
//         Assert.IsTrue(result.Any(i => i.Name.Equals("pear")));
//     }
//     [TestMethod]
//     public void TestSearchbyAmountDb_ReturnsNothing(){
        
//         //Arrange
//         var dataSet = new List<Ingredient>
//         {
//             new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 50, new UnitEntity(Unit.Gram)),
//             new Ingredient("pear", "fruit", 1, 2, 3, 4.50, 100, new UnitEntity(Unit.Gram)),
//             new Ingredient("orange", "fruit", 1, 2, 3, 4.50, 200, new UnitEntity(Unit.Gram)),
//         }.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         //Act
//         var result = mockService.SearchByAmountDb(30);

//         //Assert
//         Assert.AreEqual(0,result.Count);
//     }
    
//     [TestMethod]
//     public void TestSearchByCostDb_Returns2Items_UnderOrEqual10()
//     {
//         // Arrange
//         var dataSet = new List<Ingredient>
//         {
//             new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 50, new UnitEntity(Unit.Gram)),
//             new Ingredient("pear", "fruit", 1, 2, 3, 10, 100, new UnitEntity(Unit.Gram)),
//             new Ingredient("orange", "fruit", 1, 2, 3, 20, 200, new UnitEntity(Unit.Gram)),
//         }.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         // Act
//         var result = mockService.SearchByCostDb(10);

//         // Assert
//         Assert.AreEqual(2, result.Count);
//         Assert.IsTrue(result.Any(i => i.Name.Equals("apple")));
//         Assert.IsTrue(result.Any(i => i.Name.Equals("pear")));
//     }
//     [TestMethod]
//     public void TestSearchByCarbsDb_ReturnsIngredientsWithCarbsUnderOrEqual20()
//     {
//         // Arrange
//         var dataSet = new List<Ingredient>
//         {
//             new Ingredient("apple", "fruit", 1, 2, 10, 4.50, 10, new UnitEntity(Unit.Gram)),
//             new Ingredient("pear", "fruit", 1, 2, 20, 4.50, 10, new UnitEntity(Unit.Gram)),
//             new Ingredient("orange", "fruit", 1, 2, 30, 4.50, 10, new UnitEntity(Unit.Gram)),
//         }.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         // Act
//         var result = mockService.SearchByCarbsDb(20);

//         // Assert
//         Assert.AreEqual(2, result.Count);
//         Assert.IsTrue(result.Any(i => i.Name.Equals("apple")));
//         Assert.IsTrue(result.Any(i => i.Name.Equals("pear")));
//     }
//     [TestMethod]
//     public void TestSearchByFatDb_ReturnsIngredientsWithFatUnderOrEqual10()
//     {
//         // Arrange
//         var dataSet = new List<Ingredient>
//         {
//             new Ingredient("apple", "fruit", 1, 5, 10, 4.50, 10, new UnitEntity(Unit.Gram)),
//             new Ingredient("pear", "fruit", 1, 10, 20, 4.50, 10, new UnitEntity(Unit.Gram)),
//             new Ingredient("orange", "fruit", 1, 15, 30, 4.50, 10, new UnitEntity(Unit.Gram)),
//         }.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         // Act
//         var result = mockService.SearchByFatDb(10);

//         // Assert
//         Assert.AreEqual(2, result.Count);
//         Assert.IsTrue(result.Any(i => i.Name.Equals("apple")));
//         Assert.IsTrue(result.Any(i => i.Name.Equals("pear")));
//     }
//     [TestMethod]
//     public void TestSearchByProteinDb_ReturnsIngredientsWithProteinUnderOrEqual15()
//     {
//         // Arrange
//         var dataSet = new List<Ingredient>
//         {
//             new Ingredient("apple", "fruit", 10, 2, 10, 4.50, 10, new UnitEntity(Unit.Gram)),
//             new Ingredient("pear", "fruit", 15, 2, 20, 4.50, 10, new UnitEntity(Unit.Gram)),
//             new Ingredient("orange", "fruit", 20, 2, 30, 4.50, 10, new UnitEntity(Unit.Gram)),
//         }.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         // Act
//         var result = mockService.SearchByProteinDb(15);

//         // Assert
//         Assert.AreEqual(2, result.Count);
//         Assert.IsTrue(result.Any(i => i.Name.Equals("apple")));
//         Assert.IsTrue(result.Any(i => i.Name.Equals("pear")));
//     }

//     [TestMethod]
//     public void TestSearchByCategoryDb_ReturnsIngredientsByCategoryFruit()
//     {
//         // Arrange
//         var dataSet = new List<Ingredient>
//         {
//             new Ingredient("apple", "fruit", 1, 2, 10, 4.50, 10, new UnitEntity(Unit.Gram)),
//             new Ingredient("pear", "fruit", 1, 2, 20, 4.50, 10, new UnitEntity(Unit.Gram)),
//             new Ingredient("orange", "fruit", 1, 2, 30, 4.50, 10, new UnitEntity(Unit.Gram)),
//         }.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         // Act
//         var result = mockService.SearchByCategoryDb("fruit");

//         // Assert
//         Assert.AreEqual(3, result.Count);
//         Assert.IsTrue(result.Any(i => i.Name.Equals("apple")));
//         Assert.IsTrue(result.Any(i => i.Name.Equals("pear")));
//         Assert.IsTrue(result.Any(i => i.Name.Equals("orange")));
//     }
//     [TestMethod]
//     public void TestSearchByUnitDb_ReturnsIngredientsByUnitGram()
//     {
//         // Arrange
//         var dataSet = new List<Ingredient>
//         {
//             new Ingredient("apple", "fruit", 1, 2, 10, 4.50, 10, new UnitEntity(Unit.Gram)),
//             new Ingredient("pear", "fruit", 1, 2, 20, 4.50, 10, new UnitEntity(Unit.Kilogram)),
//             new Ingredient("orange", "fruit", 1, 2, 30, 4.50, 10, new UnitEntity(Unit.Gram)),
//         }.AsQueryable();
//         var mockSet = setUpMockSet(dataSet);
//         var mockContext = setUpMockContext(mockSet);
//         var mockService = new IngredientController(mockContext.Object);

//         // Act
//         var result = mockService.SearchByUnitDb(new UnitEntity(Unit.Gram));

//         // Assert
//         Assert.AreEqual(2, result.Count);
//         Assert.IsTrue(result.Any(i => i.Name.Equals("apple")));
//         Assert.IsTrue(result.Any(i => i.Name.Equals("orange")));
//     }

    
// }

// //To do
// //Complete search methods(find way to confirm data change)