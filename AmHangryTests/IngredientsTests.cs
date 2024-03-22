[TestClass]
public class IngredientsTests
{

    [TestMethod]
    public void TestIngredientConstructor()
    {
        //Test the ingredient constructor
    }

    [TestMethod]
    public void TestNameGetter()
    {
        //Test the name getter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");

        Assert.AreEqual("Banana", banana.Name);
    }

    [TestMethod]
    public void TestNameSetter()
    {
        //Test the name setter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Name = "newBanana";
        Assert.AreEqual("newBanana", banana.Name);
    }

    [TestMethod]
    public void TestCategoryGetter()
    {
        //Test the category getter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,","50grams");
        Assert.AreEqual("Fruit", banana.category);
        
    }

    [TestMethod]
    public void TestCategorySetter()
    {
        //Test the category setter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,","50grams");
        banana.category = "NewFruit";
        Assert.AreEqual("NewFruit", banana.category);
        
    }

    [TestMethod]
    public void TestProteinGetter()
    {
        //Test the protein getter
         Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,","50grams");
        Assert.AreEqual("Fruit", banana.protein);
    }

    [TestMethod]
    public void TestProteinSetter()
    {
        //Test the protein setter
         Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,","50grams");
         banana.protein = "2g";
        Assert.AreEqual("2g", banana.protein);
    }

    [TestMethod]
    public void TestFatGetter()
    {
        //Test the Fat getter
    }

    [TestMethod]
    public void TestFatSetter()
    {
        //Test the fat setter
    }

    [TestMethod]
    public void TestSugarGetter()
    {
        //Test the sugar getter
    }

    [TestMethod]
    public void TestSugarSetter()
    {
        //Test the sugar setter
    }

    [TestMethod]
    public void TestCarbsGetter()
    {
        //Test the Carbs getter
    }

    [TestMethod]
    public void TestCarbsSetter()
    {
        //Test the Carbs setter
    }

    [TestMethod]
    public void TestAmountGetter()
    {
        //Test the Amount getter
    }

    [TestMethod]
    public void TestAmountSetter()
    {
        //Test the Amount setter
    }
}