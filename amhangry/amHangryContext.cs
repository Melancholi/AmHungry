using Oracle.ManagedDataAccess.Client;
using Oracle.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using UserNameSpace;
using System.Collections.Generic;

public class amHangryContext : DbContext
{
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<RecipeIngredient> RecipeIngredients { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Instruction> Instructions { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<RecipeTag> RecipeTags { get; set; } // Added this line



    //public DbSet<RecipeIngredient> RecipeIngredients { get; set; }

    // public string DbPath { get; }

    // public amHangryContext(){
    // {
    // var folder = Environment.SpecialFolder.LocalApplicationData;
    // var path = Environment.GetFolderPath(folder);
    // DbPath = System.IO.Path.Join(path, "blogging.db");
    // }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseOracle(
            @"User Id=A2131305;
		Password= A2131305;
		Data Source= 198.168.52.211:1521/pdbora19c.dawsoncollege.qc.ca;");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Member>()
        .HasMany(m => m._ownedRecipes)
        .WithOne(r => r.Owner)
        .HasForeignKey(r => r.OwnerId)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Member>()
        .HasMany(m => m._favoriteRecipes)
        .WithOne() // No navigation property in Recipe for this relationship
        .HasForeignKey("MemberUserid1") // Replace with actual foreign key property name
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Member>()
        .HasMany(m => m._recentRecipeSearches)
        .WithOne() // No navigation property in Recipe for this relationship
        .HasForeignKey("MemberUserid2") // Replace with actual foreign key property name
        .OnDelete(DeleteBehavior.Cascade);

    // Repeat the above for each relationship between Recipe and Member
}
}


// The following configures EF to create a Sqlite database file in the
// special "local" folder for your platform.



