using System.ComponentModel.DataAnnotations.Schema;
using UserNameSpace;
public class FavoriteRecipe
{
    public int FavoriteRecipeId { get; set; }
    public Recipe? Recipe { get; set; }
    public Member? Member{get;set;}

    public int RecipeId { get; set; }
    public int MemberId { get; set; }
}