using Microsoft.EntityFrameworkCore;
using UserNameSpace;

public class RecipeContext : DbContext
{
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Instruction> Instructions { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<Rate> Rates { get; set; }
    public DbSet<FavoriteRecipe> FavoriteRecipes { get; set; }
    public DbSet<RecentRecipeSearch> RecentRecipeSearches { get; set; }
    public DbSet<UnitEntity> UnitEntities{get;set;}
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //put your info
        //A2131305
        optionsBuilder.UseOracle(@"User Id=A2245136;Password=sytmm12345T;Data Source=198.168.52.211:1521/pdbora19c.dawsoncollege.qc.ca;");
    }

    internal Recipe? FirstOrDefault(Func<object, bool> value)
    {
        throw new NotImplementedException();
    }
}