using UserNameSpace;
public class RecentRecipeSearch
{
    public int RecentRecipeSearchId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public int RecipeId { get; set; }
    public Recipe Recipe { get; set; }
}