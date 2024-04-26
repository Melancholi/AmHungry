using System.Numerics;
using Microsoft.EntityFrameworkCore;

namespace Test;

[TestClass]
public class IngredientControllerDBTests
{
    [TestMethod]
    public void TestCreatingIngredient_AddedToDB_Once_Success(){
        //Arrange
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();

        //Because of the data selection from inside CreateIngredient, Have to do this
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        
        //Act
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("apple","fruit",1,2,3,4.50,2, new UnitEntity(Unit.Gram));
        mockService.CreateIngredientDB(ingredient);

        //Assert
        mockSet.Verify(m => m.Add(It.IsAny<Ingredient>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void TestCreatingIngredient_FailsWhenIngredientExists()
    {
        // Arrange
        var existingIngredient = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        var data = new List<Ingredient> { existingIngredient }.AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(data.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(data.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(data.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);

        // Act
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient newIngredient = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));

        mockService.CreateIngredientDB(newIngredient);
    }

    [TestMethod]
    public void CreateUnitDB_UnitDoesNotExist_ShouldAddUnitToDatabase()
    {
        // Arrange
        var dataSet = new List<UnitEntity>().AsQueryable();
        var mockSet = new Mock<DbSet<UnitEntity>>();

        mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.UnitEntities).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        

        // Act
        var unitToAdd = new UnitEntity(Unit.Gram);
        mockService.CreateUnitDB(unitToAdd);

        // Assert
        mockSet.Verify(m => m.Add(It.IsAny<UnitEntity>()), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateUnitDB_UnitExists_ShouldThrowArgumentException()
    {
        // Arrange
        var existingUnit = new UnitEntity(Unit.Gram);
        var dataSet = new List<UnitEntity>{ existingUnit }.AsQueryable();
        var mockSet = new Mock<DbSet<UnitEntity>>();

        mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<UnitEntity>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.UnitEntities).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);

        // Act and Assert
        var unitToAdd = new UnitEntity(Unit.Gram);
        mockService.CreateUnitDB(unitToAdd);
    }

    [TestMethod]
    public void DeleteIngredientDb_IngredientExists_DeleteIngredientFromDatabase()
    {
        // Arrange
        var existingIngredient = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        var dataSet = new List<Ingredient>{ existingIngredient }.AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();

        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        // Act
        mockService.DeleteIngredientDb(existingIngredient);

        // Assert
        mockSet.Verify(m => m.Remove(existingIngredient), Times.Once());
        mockContext.Verify(m => m.SaveChanges(), Times.Once());
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void DeleteIngredientDb_IngredientDoesNotExist_ThrowArgumentException()
    {
        // Arrange
        var nonExistingIngredient = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();

        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);

        // Act and Assert
        mockService.DeleteIngredientDb(nonExistingIngredient);
    }

    [TestMethod]
    public void TestUpdateIngredientProteinDb_Success(){

        //Arrange
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();
        
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        //Act
        mockService.CreateIngredientDB(ingredientToUpdate);
        mockService.SetCurrentIngredient(ingredientToUpdate);
        mockService.UpdateIngredientProteinDb(10);

        //Assert
        //this is twice because I had to also create the column in the database
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
    }
    [TestMethod]
    public void TestUpdateIngredientFatDb_Success(){

        //Arrange
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();
        
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        //Act
        mockService.CreateIngredientDB(ingredientToUpdate);
        mockService.SetCurrentIngredient(ingredientToUpdate);
        mockService.UpdateIngredientFatDb(10);

        //Assert
        //this is twice because I had to also create the column in the database
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
    }
    [TestMethod]
    public void TestUpdateIngredientCarbsDb_Success(){

        //Arrange
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();
        
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        //Act
        mockService.CreateIngredientDB(ingredientToUpdate);
        mockService.SetCurrentIngredient(ingredientToUpdate);
        mockService.UpdateIngredientCarbsDb(10);

        //Assert
        //this is twice because I had to also create the column in the database
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
    }
    [TestMethod]
    public void TestUpdateIngredientCostDb_Success(){

        //Arrange
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();
        
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        //Act
        mockService.CreateIngredientDB(ingredientToUpdate);
        mockService.SetCurrentIngredient(ingredientToUpdate);
        mockService.UpdateIngredientCostDb(10);

        //Assert
        //this is twice because I had to also create the column in the database
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
    }
    [TestMethod]
    public void TestUpdateIngredientAmountDb_Success(){

        //Arrange
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();
        
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        //Act
        mockService.CreateIngredientDB(ingredientToUpdate);
        mockService.SetCurrentIngredient(ingredientToUpdate);
        mockService.UpdateIngredientAmountDb(10);

        //Assert
        //this is twice because I had to also create the column in the database
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
    }
    [TestMethod]
    public void TestUpdateIngredientCategoryDb_Success(){

        //Arrange
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();
        
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        //Act
        mockService.CreateIngredientDB(ingredientToUpdate);
        mockService.SetCurrentIngredient(ingredientToUpdate);
        mockService.UpdateIngredientCategoryDb("Meat");

        //Assert
        //this is twice because I had to also create the column in the database
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
    }
    [TestMethod]
    public void TestUpdateIngredientNameDb_Success(){

        //Arrange
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();
        
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        //Act
        mockService.CreateIngredientDB(ingredientToUpdate);
        mockService.SetCurrentIngredient(ingredientToUpdate);
        mockService.UpdateIngredientNameDb("Pear");

        //Assert
        //this is twice because I had to also create the column in the database
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
    }
    [TestMethod]
    public void TestUpdateIngredientUnitDb_Success(){

        //Arrange
        var dataSet = new List<Ingredient>().AsQueryable();
        var mockSet = new Mock<DbSet<Ingredient>>();
        
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Provider).Returns(dataSet.Provider);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.Expression).Returns(dataSet.Expression);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.ElementType).Returns(dataSet.ElementType);
        mockSet.As<IQueryable<Ingredient>>().Setup(m => m.GetEnumerator()).Returns(dataSet.GetEnumerator());

        var mockContext = new Mock<RecipeContext>();
        mockContext.Setup(m => m.Ingredients).Returns(mockSet.Object);
        var mockService = new IngredientController(mockContext.Object);
        Ingredient ingredientToUpdate = new Ingredient("apple", "fruit", 1, 2, 3, 4.50, 2, new UnitEntity(Unit.Gram));
        //Act
        mockService.CreateIngredientDB(ingredientToUpdate);
        mockService.SetCurrentIngredient(ingredientToUpdate);
        mockService.UpdateIngredientUnitDb(new UnitEntity(Unit.Kilogram));

        //Assert
        //this is twice because I had to also create the column in the database
        mockContext.Verify(m => m.SaveChanges(), Times.Exactly(2));
    }
}