using Microsoft.EntityFrameworkCore;
using UserNameSpace;

public class RecipeContext : DbContext
{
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
        //put your info
        //A2131305
        optionsBuilder.UseOracle(@"User Id=A2235372;Password=databases4REsm_t;Data Source=198.168.52.211:1521/pdbora19c.dawsoncollege.qc.ca;");
    }

    internal Recipe? FirstOrDefault(Func<object, bool> value)
    {
        throw new NotImplementedException();
    }
}