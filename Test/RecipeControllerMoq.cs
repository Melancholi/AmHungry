namespace Test;
using Microsoft.EntityFrameworkCore;
using Moq;
using UserNameSpace;

[TestClass]
public class RecipeControllerMoq
{
    [TestMethod]
    public void CreateValidRecipe_SavesRecipeUsingContext()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var mockTags = new Mock<DbSet<Tag>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        var data = tags.AsQueryable();
        var recipeData = new List<Recipe>().AsQueryable();
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Provider).Returns(data.Provider);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Expression).Returns(data.Expression);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.ElementType).Returns(data.ElementType);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.GetEnumerator()).Returns(data.GetEnumerator());

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);
        mockContext.Setup(r => r.Tags).Returns(mockTags.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.CreateRecipeDB("Recipe1", member, "description", 10, 10, instructions, tags, 1, listIngredients);

        //Assert
        mockSet.Verify(r => r.Add(It.IsAny<Recipe>()), Times.Once());
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }


    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void CreateRecipe_InvalidNameNoSave()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var mockTags = new Mock<DbSet<Tag>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var data = tags.AsQueryable();
        var recipeData = new List<Recipe> { recipe }.AsQueryable();
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Provider).Returns(data.Provider);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Expression).Returns(data.Expression);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.ElementType).Returns(data.ElementType);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.GetEnumerator()).Returns(data.GetEnumerator());

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);
        mockContext.Setup(r => r.Tags).Returns(mockTags.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.CreateRecipeDB("cake", member, "description", 10, 10, instructions, tags, 1, listIngredients);

    }



    [TestMethod]
    public void RateRecipe_SavesRatingUsingContext()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Rate>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };


        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        mockContext.Setup(r => r.Rates).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);
        //Act
        service.RateRecipeDB("Danny", 5);

        //Assert
        mockSet.Verify(r => r.Add(It.IsAny<Rate>()), Times.Once());
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }


    [TestMethod]
    public void UpdateRecipeName_SaveNewName()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        service.UpdateRecipeNameDB("newName");

        //Assert
        Assert.AreEqual("newName", service.CurrentRecipe.Name);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }



    [TestMethod]
    public void UpdateRecipeName_NoSaveNewName()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        Recipe recipe2 = new Recipe("ExistName", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe, recipe2 }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        service.UpdateRecipeNameDB("ExistName");

        //Assert
        Assert.AreEqual("cake", service.CurrentRecipe.Name);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }



    [TestMethod]
    public void UpdateRecipeDescription_SaveNewDescription()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        service.UpdateRecipeDescriptionDB("new description");

        //Assert
        Assert.AreEqual("new description", service.CurrentRecipe.Description);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }




    [TestMethod]
    public void UpdateRecipeDescription_NoSaveNewDescription()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        service.UpdateRecipeDescriptionDB("");

        //Assert
        Assert.AreEqual("cake recipe", service.CurrentRecipe.Description);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }



    [TestMethod]
    public void UpdateRecipePreparationTime_SaveNewPreparationTime()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        service.UpdatePreparationTimeDB(10);

        //Assert
        Assert.AreEqual(10, service.CurrentRecipe.PreparationTime);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }


    [TestMethod]
    public void UpdateRecipePreparationTime_NoSaveNewPreparationTime()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        service.UpdatePreparationTimeDB(10);

        //Assert
        Assert.AreEqual(10, service.CurrentRecipe.PreparationTime);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }




    [TestMethod]
    public void UpdateRecipeCookingTime_SaveNewCookingTime()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        service.UpdateCookingTimeDB(40);

        //Assert
        Assert.AreEqual(40, service.CurrentRecipe.CookingTime);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }


    [TestMethod]
    public void UpdateRecipeCookingTime_NoSaveNewCookingTime()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        service.UpdateCookingTimeDB(-55);

        //Assert
        Assert.AreEqual(10, service.CurrentRecipe.CookingTime);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }


    [TestMethod]
    public void UpdateRecipeInstructions_SaveNewInstructions()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        List<Instruction> instructions2 = new List<Instruction> { new Instruction("Step 3"), new Instruction("Step 4") };
        service.UpdateRecipeInstructionsDB(instructions2);

        //Assert
        CollectionAssert.AreEqual(instructions2, service.CurrentRecipe.Instructions);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }



    [TestMethod]
    public void UpdateRecipeInstructions_NoSaveNewInstructions()
    {
        //Arrange
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        Recipe recipe = new Recipe("cake", member, "cake recipe", 10, 10, instructions, tags, 3, listIngredients);
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        service.SetCurrentRecipe(recipe);

        //Act
        List<Instruction> instructions2 = new List<Instruction> { new Instruction("Step 3"), new Instruction("Step 4") };
        service.UpdateRecipeInstructionsDB(instructions2);

        //Assert
        CollectionAssert.AreEqual(instructions2, service.CurrentRecipe.Instructions);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }

}