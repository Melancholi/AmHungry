public class Tag
{
    public int TagId { get; set; }
    public string Name { get; set; }
    public List<RecipeTag> RecipeTags { get; set; }
    private Tag()
    {

    }
}