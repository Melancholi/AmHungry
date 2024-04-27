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
        Member member = new Member("Tommy", "123456");
        List<Instruction> instructions = new List<Instruction> { new Instruction("Step 1"), new Instruction("Step 2") };
        List<Tag> tags = new List<Tag> { new Tag("Healthy"), new Tag("Easy") };
        UnitEntity unit = new UnitEntity(Unit.Gram);
        Ingredient ingredient = new Ingredient("tomato", "food", 33, 33, 33, 10, 1, unit);
        RecipeIngredient recipeIngredient = new RecipeIngredient();
        recipeIngredient.Ingredient = ingredient;
        recipeIngredient.Quantity = 1;
        List<RecipeIngredient> listIngredients = new List<RecipeIngredient> { recipeIngredient };

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var mockTags = new Mock<DbSet<Tag>>();
        var tagdata = tags.AsQueryable();
        var recipeData = new List<Recipe>().AsQueryable();
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Provider).Returns(tagdata.Provider);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Expression).Returns(tagdata.Expression);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.ElementType).Returns(tagdata.ElementType);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.GetEnumerator()).Returns(tagdata.GetEnumerator());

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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var mockTags = new Mock<DbSet<Tag>>();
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
        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Rate>>();

        mockContext.Setup(r => r.Rates).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);
        //Act
        service.RateRecipeDB("Danny", 5, recipe);

        //Assert
        mockSet.Verify(r => r.Add(It.IsAny<Rate>()), Times.Once());
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }


    [TestMethod]
    public void UpdateRecipeName_SaveNewName()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var recipeData = new List<Recipe> { recipe }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdateRecipeNameDB("newName", recipe);

        //Assert
        Assert.AreEqual("newName", recipe.Name);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }

    [TestMethod]
    public void UpdateRecipeName_NoSaveNewName()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var recipeData = new List<Recipe> { recipe, recipe2 }.AsQueryable();

        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Provider).Returns(recipeData.Provider);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.Expression).Returns(recipeData.Expression);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.ElementType).Returns(recipeData.ElementType);
        mockSet.As<IQueryable<Recipe>>().Setup(r => r.GetEnumerator()).Returns(recipeData.GetEnumerator());

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdateRecipeNameDB("ExistName", recipe);

        //Assert
        Assert.AreEqual("cake", recipe.Name);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }

    [TestMethod]
    public void UpdateRecipeDescription_SaveNewDescription()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdateRecipeDescriptionDB("new description", recipe);

        //Assert
        Assert.AreEqual("new description", recipe.Description);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }

    [TestMethod]
    public void UpdateRecipeDescription_NoSaveNewDescription()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdateRecipeDescriptionDB("", recipe);

        //Assert
        Assert.AreEqual("cake recipe", recipe.Description);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }



    [TestMethod]
    public void UpdateRecipePreparationTime_SaveNewPreparationTime()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdatePreparationTimeDB(40, recipe);

        //Assert
        Assert.AreEqual(40, recipe.PreparationTime);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }


    [TestMethod]
    public void UpdateRecipePreparationTime_NoSaveNewPreparationTime()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdatePreparationTimeDB(-55, recipe);

        //Assert
        Assert.AreEqual(10, recipe.PreparationTime);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }

    [TestMethod]
    public void UpdateRecipeCookingTime_SaveNewCookingTime()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdateCookingTimeDB(40, recipe);

        //Assert
        Assert.AreEqual(40, recipe.CookingTime);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }

    [TestMethod]
    public void UpdateRecipeCookingTime_NoSaveNewCookingTime()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdateCookingTimeDB(-55, recipe);

        //Assert
        Assert.AreEqual(10, recipe.CookingTime);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }


    [TestMethod]
    public void UpdateRecipeInstructions_SaveNewInstructions()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        List<Instruction> instructions2 = new List<Instruction> { new Instruction("Step 3"), new Instruction("Step 4") };
        service.UpdateRecipeInstructionsDB(instructions2, recipe);

        //Assert
        CollectionAssert.AreEqual(instructions2, recipe.Instructions);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }



    [TestMethod]
    public void UpdateRecipeInstructions_NoSaveNewInstructions()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();

        mockContext.Setup(r => r.Recipes).Returns(mockSet.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        List<Instruction> instructions2 = new List<Instruction> { null };
        service.UpdateRecipeInstructionsDB(instructions2, recipe);

        //Assert
        CollectionAssert.AreEqual(instructions, recipe.Instructions);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }

    [TestMethod]
    public void UpdateRecipeTags_SaveNewTags()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var mockTags = new Mock<DbSet<Tag>>();

        var data = tags.AsQueryable();
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Provider).Returns(data.Provider);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Expression).Returns(data.Expression);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.ElementType).Returns(data.ElementType);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.GetEnumerator()).Returns(data.GetEnumerator());

        mockContext.Setup(r => r.Tags).Returns(mockTags.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        List<Tag> newTags = new List<Tag> { new Tag("Fast") };
        service.UpdateRecipeTagsDB(newTags, recipe);

        //Assert
        CollectionAssert.AreEqual(newTags, recipe.Tags);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());
    }


    [TestMethod]
    public void UpdateRecipeTags_NoSaveNewTags()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var mockTags = new Mock<DbSet<Tag>>();

        var data = tags.AsQueryable();
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Provider).Returns(data.Provider);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Expression).Returns(data.Expression);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.ElementType).Returns(data.ElementType);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.GetEnumerator()).Returns(data.GetEnumerator());

        mockContext.Setup(r => r.Tags).Returns(mockTags.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        List<Tag> newTags = new List<Tag> { new Tag("") };
        service.UpdateRecipeTagsDB(newTags, recipe);

        //Assert
        CollectionAssert.AreEqual(tags, recipe.Tags);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }

    [TestMethod]
    public void UpdateRecipeServing_SaveNewServing()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var mockTags = new Mock<DbSet<Tag>>();

        var data = tags.AsQueryable();
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Provider).Returns(data.Provider);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Expression).Returns(data.Expression);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.ElementType).Returns(data.ElementType);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.GetEnumerator()).Returns(data.GetEnumerator());

        mockContext.Setup(r => r.Tags).Returns(mockTags.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdateRecipeServingDB(5, recipe);

        //Assert
        Assert.AreEqual(5, recipe.Servings);
        mockContext.Verify(r => r.SaveChanges(), Times.Once());

    }

    [TestMethod]
    public void UpdateRecipeServing_NoSaveNewServing()
    {
        //Arrange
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

        var mockContext = new Mock<RecipeContext>();
        var mockSet = new Mock<DbSet<Recipe>>();
        var mockTags = new Mock<DbSet<Tag>>();

        var data = tags.AsQueryable();
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Provider).Returns(data.Provider);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.Expression).Returns(data.Expression);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.ElementType).Returns(data.ElementType);
        mockTags.As<IQueryable<Tag>>().Setup(r => r.GetEnumerator()).Returns(data.GetEnumerator());

        mockContext.Setup(r => r.Tags).Returns(mockTags.Object);

        var service = new RecipeController(mockContext.Object);

        //Act
        service.UpdateRecipeServingDB(-5, recipe);

        //Assert
        Assert.AreEqual(3, recipe.Servings);
        mockContext.Verify(r => r.SaveChanges(), Times.Never());

    }






}