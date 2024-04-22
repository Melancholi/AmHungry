RecipeContext db = new RecipeContext();
AdminController service = new AdminController(db);
service.CreateAdminDB("Thiha", "password123");
