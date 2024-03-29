namespace Test;

[TestClass]
public class IngredientsTests
{
    [TestMethod]
    public void TestIngredientConstructor()
    {
        //Test the ingredient constructor
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");

    }
    [TestMethod]
    public void TestNameGetter()
    {
        //Test the name getter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("banana", banana.Name);
    }

    [TestMethod]
    public void TestNameSetter()
    {
        //Test the name setter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Name = "newBanana";
        Assert.AreEqual("newBanana", banana.Name);
    }

    [TestMethod]
    public void TestCategoryGetter()
    {
        //Test the category getter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("Fruit", banana.Category);

    }

    [TestMethod]
    public void TestCategorySetter()
    {
        //Test the category setter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Category = "NewFruit";
        Assert.AreEqual("NewFruit", banana.Category);

    }

    [TestMethod]
    public void TestProteinGetter()
    {
        //Test the protein getter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("221g", banana.Protein);
    }

    [TestMethod]
    public void TestProteinSetter()
    {
        //Test the protein setter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Protein = "2g";
        Assert.AreEqual("2g", banana.Protein);
    }

    [TestMethod]
    public void TestFatGetter()
    {
        //Test the Fat getter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("133g", banana.Fat);
    }

    [TestMethod]
    public void TestFatSetter()
    {
        //Test the fat setter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Fat = "20g";
        Assert.AreEqual("20g", banana.Fat);
    }

    [TestMethod]
    public void TestSugarGetter()
    {
        //Test the sugar getter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        Assert.AreEqual("1000g", banana.Sugar);
    }

    [TestMethod]
    public void TestSugarSetter()
    {
        //Test the sugar setter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Sugar = "20g";
        Assert.AreEqual("20g", banana.Sugar);
    }

    [TestMethod]
    public void TestCarbsGetter()
    {
        //Test the Carbs getter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g", "50grams");
        Assert.AreEqual("1000g", banana.Carbs);
    }

    [TestMethod]
    public void TestCarbsSetter()
    {
        //Test the Carbs setter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Carbs = "500g";
        Assert.AreEqual("500g", banana.Carbs);
    }

    [TestMethod]
    public void TestAmountGetter()
    {
        //Test the Amount getter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50g");
        Assert.AreEqual("50g", banana.Amount);

    }

    [TestMethod]
    public void TestAmountSetter()
    {
        //Test the Amount setter
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "50grams");
        banana.Amount = "1cup";
        Assert.AreEqual("1cup", banana.Amount);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestAmountFieldExceptionNull()
    {
        //act
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "1000g,", "");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestCarbsFieldExceptionNull()
    {
        //act
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "1000g", "", "1cup");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestSugarFieldExceptionNull()
    {
        //act
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "133g", "", "1000g", "1cup");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestFatsFieldExceptionNull()
    {
        //act
        Ingredient banana = new Ingredient("banana", "Fruit", "221g", "", "1000g", "1000g", "1cup");
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestProtiensFieldExceptionNull()
    {
        //act
        Ingredient banana = new Ingredient("banana", "Fruit", "", "100g", "1000g", "1000g", "1cup");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestCategoryFieldExceptionNull()
    {
        //act
        Ingredient banana = new Ingredient("banana", "", "221g", "100g", "1000g", "1000g", "1cup");
    }
   
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestNameFieldExceptionNull()
    {
        //act
        Ingredient banana = new Ingredient("", "Fruit", "221g", "", "1000g", "1000g", "1cup");
    }


}