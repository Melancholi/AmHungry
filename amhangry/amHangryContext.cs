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

    public string DbPath { get; }

    public amHangryContext(){
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        Console.WriteLine(path);
        DbPath = System.IO.Path.Join(path, "Library.db");
    }
    }


    // The following configures EF to create a Sqlite database file in the
    // special "local" folder for your platform.
 protected override void
	  OnConfiguring(DbContextOptionsBuilder optionsBuilder){
   optionsBuilder.UseOracle(@"User Id=A2131305;  	 				Password=<youroraclepassword>;
		Data Source=<host>:/<servicename>;");  
        }
    }

