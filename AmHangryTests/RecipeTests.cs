using System.Reflection.Emit;
using System.Xml.Serialization;
using UserNameSpace;

[TestClass]
public class RecipeTests{
    
    [TestMethod]
    public void testOwnerGetter(){
        //Test getter
        User Danny = new User();
        List<string> tags = new List<string> {"desert", "hot"};
        List<Ingredients> ingredients = new List<Ingredients>();
        List<string> instructions = new List<string>{"put in the oven"};
        Recipe applepie = new Recipe("applepie", Danny, "A apple pie", 10, 10, instructions,tags,ingredients);


        Assert.AreEqual(Danny, Recipe.User);
    }

    [TestMethod]
    public void testOwnerSetter(){
        //test setter
    }

    [TestMethod]
    public void testDescrptionGetter(){
        //test getter
    }

    [TestMethod]
    public void testDescriptionSetter(){
        //test setter
    }

    [TestMethod]
    public void testPreparationTimeGetter(){
        //test getter
    }

    [TestMethod]
    public void testPreparationTimeSetter(){
        //test setter
    }

    [TestMethod]
    public void testCookingTimeGetter(){
        //test getter
    }

    [TestMethod]
    public void testCookingTimeSetter(){
        //test setter
    }

    [TestMethod]
    public void testTotalTimeGetter(){
        //test getter
    }

    [TestMethod]
    public void testTotalTimeSetter(){
        //test setter
    }

    [TestMethod]
    public void testInstructionGetter(){
        //test getter
    }

    [TestMethod]
    public void testInstructionSetter(){
        //test setter
    }
    
    [TestMethod]
    public void testRatingsGetter(){
        //test getter
    }

    [TestMethod]
    public void testRatingsSetter(){
        //test setter
    }

    [TestMethod]
    public void testTagsGetter(){
        //test getter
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