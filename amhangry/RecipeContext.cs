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
    public DbSet<FavoriteRecipe> favoriteRecipes { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseOracle(@"User Id=A1435162;Password=edwinedwin;Data Source=198.168.52.211:1521/pdbora19c.dawsoncollege.qc.ca;");
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.Owner)
            .WithMany(m => m.OwnedRecipes)
            .HasForeignKey(r => r.OwnerId);
    }
}