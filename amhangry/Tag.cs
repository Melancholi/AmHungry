public class Tag
{
    public int TagId { get; set; }
    public string Name { get; set; }

    public Tag(string name)
    {
        Name = name;
    }
}