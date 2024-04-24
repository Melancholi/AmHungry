using System.Data.Common;
using Microsoft.EntityFrameworkCore.Infrastructure;
using UserNameSpace;

RecipeContext recipeContext = new RecipeContext();  
ConsoleWriter consoleWriter = new ConsoleWriter();
MemberController mc = new MemberController(recipeContext, consoleWriter);
//create 
//mc.CreateMemberDB("Danny", "123456");
//read 
mc.CurrentMember = mc.GetMember("Danny");

mc.UpdateUserDescriptionDb("New Description on the database!");
 
