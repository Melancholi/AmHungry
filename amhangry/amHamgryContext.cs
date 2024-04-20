using System;
using Microsoft.EntityFrameworkCore;
using UserNameSpace;
    public class amHangryContext : DbContext
    {
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<Recipe> Recipes { get; set; }

        public DbSet<User> Users{get; set;}

        public DbSet<Member> Members{get;set;}
        
        public DbSet<Admin> Admins{get;set;}
        public string DbPath { get; }

        public amHangryContext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            Console.WriteLine(path);
            DbPath = System.IO.Path.Join(path, "Library.db");
        }

        // The following configures EF to create a Sqlite database file in the
        // special "local" folder for your platform.
       protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder){
            optionsBuilder.UseOracle(@"User Id=A2131305;Password=A2131305;
		Data Source=198.168.52.211:1521/pdbora19c.dawsoncollege.qc.ca");  }

    }
    

