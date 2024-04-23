using Microsoft.EntityFrameworkCore.Infrastructure;
using UserNameSpace;

RecipeContext db =  new RecipeContext();
MemberController mc = new MemberController(db);
//Member danny = new Member("Danny", "password");
//mc.CreateMemberDB("Danny", "password");

Console.WriteLine(mc.VerifyLoginDB("Danny","password"));