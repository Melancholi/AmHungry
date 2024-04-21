using UserNameSpace;

public class Rating
{
    public int RatingId { get; set; }
    public int Value { get; set; } // Rating value (e.g., 1-5)
    public string UserId { get; set; } // ID of the user who gave the rating
    public int RecipeId { get; set; } // ID of the recipe that was rated

    // Navigation properties
    public User User { get; set; }
    public Recipe Recipe { get; set; }
}