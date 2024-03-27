using System.Reflection.Emit;
using System.Xml.Serialization;
using UserNameSpace;

[TestClass]
public class RecipeTests{
    
    [TestMethod]
    public void testOwnerGetter(){
        //Test getter
        //arrange
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        //assert
        Assert.AreEqual(Danny, applepie.Owner);
    }

    [TestMethod]
    public void testOwnerSetter(){
        //test setter
        //arrange
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act

        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        User Kevin = new User();
        applepie.Owner = Kevin;

        //assert
        Assert.AreEqual(Kevin, applepie.Owner);
    }

    [TestMethod]
    public void testDescrptionGetter(){
        //test getter
        //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        //assert
        Assert.AreEqual("A apple pie",applepie.Description);
    }

    [TestMethod]
    public void testDescriptionSetter(){
        //test setter
        //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        applepie.Description = "A lovely apple pie";
        //assert
        Assert.AreEqual("A lovely apple pie",applepie.Description);
    }

    [TestMethod]
    public void testPreparationTimeGetter(){
        //test getter
        //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        //assert
        Assert.AreEqual(10,applepie.PreparationTime);
    }

    [TestMethod]
    public void testPreparationTimeSetter(){
        //test setter
          //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        applepie.PreparationTime = 11;
        //assert
        Assert.AreEqual(11,applepie.Description);
    }

    [TestMethod]
    public void testCookingTimeGetter(){
        //test getter
        //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        //assert
        Assert.AreEqual(10,applepie.CookingTime);
    }

    [TestMethod]
    public void testCookingTimeSetter(){
        //test setter
          //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        applepie.CookingTime = 12;
        //assert
        Assert.AreEqual(12,applepie.CookingTime);
    }

    [TestMethod]
    public void testTotalTimeGetter(){
        //test getter
        //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        //assert
        Assert.AreEqual(20,applepie.TotalTime);
    }
    [TestMethod]
    public void testInstructionGetter(){
        //test getter
          //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        //assert
        Assert.AreEqual("put in the oven",applepie.Description);
    }

    [TestMethod]
    public void testInstructionSetter(){
        //test setter
        //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        applepie.Description = "put in the oven at 420f";
        //assert
        Assert.AreEqual("put in the oven at 420f",applepie.Description);
    }
    
    [TestMethod]
    public void testRatingsGetter(){
        //test getter
        //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        applepie.Ratings = 5;
        //assert
        Assert.AreEqual(5,applepie.Ratings);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void testRatingsException(){
        //test setter
        //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        applepie.Ratings = 6;
        //assert
    }

    [TestMethod]
    public void testTagsGetter(){
        //test getter
        //arrange 
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        //act
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);
        applepie.Description = "put in the oven at 420f";
        //assert
        Assert.AreEqual("put in the oven at 420f",applepie.Description);
    }

    [TestMethod]
    public void testTagsSetter(){
        //test setter
    }
   
    [TestMethod]
    public void testIngredientsGetter(){
        //test getter
    }

    [TestMethod]
    public void testIngredientsSetter(){
        //test setter
    }

    public void testRecipeConstructor(){
        //Test the constructor here.
    }
    
}