using System.Reflection;

[TestClass]
public class IngredientsTests
{

    [TestMethod]
    public void TestIngredientConstructor()
    {
        //Test the ingredient constructor
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");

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
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("Fruit", banana.Category);

    }

    [TestMethod]
    public void TestCategorySetter()
    {
        //Test the category setter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Category = "NewFruit";
        Assert.AreEqual("NewFruit", banana.Category);

    }

    [TestMethod]
    public void TestProteinGetter()
    {
        //Test the protein getter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("Fruit", banana.Protein);
    }

    [TestMethod]
    public void TestProteinSetter()
    {
        //Test the protein setter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Protein = "2g";
        Assert.AreEqual("2g", banana.Protein);
    }

    [TestMethod]
    public void TestFatGetter()
    {
        //Test the Fat getter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("133g", banana.Fat);
    }

    [TestMethod]
    public void TestFatSetter()
    {
        //Test the fat setter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Fat = "20g";
        Assert.AreEqual("20g", banana.Fat);
    }

    [TestMethod]
    public void TestSugarGetter()
    {
        //Test the sugar getter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("1000g", banana.Sugar);
    }

    [TestMethod]
    public void TestSugarSetter()
    {
        //Test the sugar setter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Sugar = "20g";
        Assert.AreEqual("20g", banana.Sugar);
    }

    [TestMethod]
    public void TestCarbsGetter()
    {
        //Test the Carbs getter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("1000g", banana.Carbs);
    }

    [TestMethod]
    public void TestCarbsSetter()
    {
        //Test the Carbs setter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Carbs = "500g";
        Assert.AreEqual("500g", banana.Carbs);
    }

    [TestMethod]
    public void TestAmountGetter()
    {
        //Test the Amount getter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50g");
        Assert.AreEqual("50g", banana.Amount);

    }

    [TestMethod]
    public void TestAmountSetter()
    {
        //Test the Amount setter
        Ingredients banana = new Ingredients("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Amount = "1cup";
        Assert.AreEqual("1cup", banana.Carbs);
    }
}