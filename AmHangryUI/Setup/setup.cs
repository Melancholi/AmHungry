using Humanizer;
using UserNameSpace;

RecipeContext rc = new RecipeContext();
MemberController memberController = new MemberController(rc);
AdminController adminController = new AdminController(rc);
IngredientController ingredientController = new IngredientController(rc);
RecipeController recipeController = new RecipeController(rc);

List<UnitEntity> unitEntities = new List<UnitEntity>{
    new UnitEntity(Unit.Gram),
    new UnitEntity(Unit.Kilogram),
    new UnitEntity(Unit.Milliliter),
    new UnitEntity(Unit.Liter),
};

foreach(UnitEntity singleUnit in unitEntities){
    ingredientController.CreateUnit(singleUnit);
}

UnitEntity a = new UnitEntity();

UnitEntity? gramUnit = rc.UnitEntities 
   .SingleOrDefault(u => u.Unit == Unit.Gram);

UnitEntity? kilogramUnit = rc.UnitEntities 
   .SingleOrDefault(u => u.Unit == Unit.Kilogram);

UnitEntity? milliliterUnit = rc.UnitEntities 
   .SingleOrDefault(u => u.Unit == Unit.Milliliter);

UnitEntity? literUnit = rc.UnitEntities 
   .SingleOrDefault(u => u.Unit == Unit.Liter);


List<Ingredient> dbingredients = new List<Ingredient>{
    new Ingredient("Flour", "Grains", 13, 1, 95, 2.00, 100, gramUnit),
    new Ingredient("Eggs", "Dairy", 6, 5, 1, 3.97, 71, gramUnit),
    new Ingredient("Tomatoes", "Vegetables", 1, 0, 5, 0.62, 125, gramUnit),
    new Ingredient("Chicken Breast", "Meat", 31, 4, 0, 1.51, 100, gramUnit),
    new Ingredient("Rice", "Grains", 3, 1, 28, 0.50, 100, gramUnit),
    new Ingredient("Spinach", "Vegetables", 2, 0, 4, 4.22, 100, gramUnit),
    new Ingredient("Milk", "Dairy", 4, 4, 5, 0.26, 100, milliliterUnit),
    new Ingredient("Water", "Beverages", 0, 0, 0, 1.50, 100, literUnit),
    new Ingredient("Melon", "Fruits", 24, 6, 244, 4.50, 3, kilogramUnit)
};
foreach(Ingredient ingredient in dbingredients){
    ingredientController.CreateIngredient(ingredient);
}

memberController.CreateMember("member1", "passwd1");
memberController.CreateMember("member2", "passwd2");
adminController.CreateAdmin("admin1", "passwd1");
adminController.CreateAdmin("admin2", "passwd2");



