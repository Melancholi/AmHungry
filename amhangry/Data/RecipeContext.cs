using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using UserNameSpace;

public class RecipeContext : DbContext
{
    // private static RecipeContext instance;
    // private RecipeContext() { }

    public virtual DbSet<Recipe> Recipes { get; set; }
    public virtual DbSet<Ingredient> Ingredients { get; set; }
    public virtual DbSet<Member> Members { get; set; }
    public virtual DbSet<Admin> Admins { get; set; }
    public virtual DbSet<Instruction> Instructions { get; set; }
    public virtual DbSet<Tag> Tags { get; set; }
    public virtual DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public virtual DbSet<Rate> Rates { get; set; }
    public virtual DbSet<FavoriteRecipe> FavoriteRecipes { get; set; }
    public virtual DbSet<RecentRecipeSearch> RecentRecipeSearches { get; set; }
    public virtual DbSet<UnitEntity> UnitEntities { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //Login with your information here
        optionsBuilder.UseOracle(@"User Id=A2245136;Password=sytmm12345T;Data Source=198.168.52.211:1521/pdbora19c.dawsoncollege.qc.ca;");
    }

    // public static RecipeContext GetInstance()
    // {
    //     if (instance == null)
    //     {
    //         instance = new RecipeContext();
    //     }

    //     return instance;
    // }

    internal Recipe? FirstOrDefault(Func<object, bool> value)
    {
        throw new NotImplementedException();
    }
}