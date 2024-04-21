public class Tag
{
    public int TagId { get; set; }
    public string Name { get; set; }
    public List<Recipe> Recipes { get; set; } = new List<Recipe>();
}