using UserNameSpace;
using System.Reflection.Metadata;

public class Recipe
{
    //fields
    private string name;
    private User owner;
    private string description;
    private double preparationTime;
    private double cookingTime;
    private double totalTime;
    private string instructions;
    private int ratings;
    private string[] tags;
    private Ingredients[] ingredients;

    //properties
    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("Name cannot be empty or null!");
            }

            if (value.Length < 4)
            {
                throw new ArgumentException("Name can't be shorter than 4 characters");
            }
            if (value.Length > 50)
            {
                throw new ArgumentException("Name is too long");
            }

            name = value;
        }
    }
    private User Owner
    {
        get { return owner; }
        set
        {
            if (value == null)
            {
                throw new ArgumentException("Owner can't be null");
            }

            if (string.IsNullOrEmpty(value.Username))
            {
                throw new ArgumentException("Owner's name can't be null/empty!");
            }
            owner = value;
        }
    }
    private string Description
    {
        get { return description; }
        set { 
            if (value.Length <4){
                throw new ArgumentException("Description is too short");
            }
            
            description = value; }
    }
    private double PreparationTime
    {
        get { return preparationTime; }
        set { preparationTime = value; }
    }
    private double CookingTime
    {
        get { return cookingTime; }
        set { cookingTime = value; }
    }
    private double TotalTime
    {
        get { return preparationTime; }
        set { preparationTime = value; }
    }
    private string Instructions
    {
        get { return instructions; }
        set { instructions = value; }
    }
    private int Ratings
    {
        get { return ratings; }
        set { ratings = value; }
    }
    private string[] Tags
    {
        get { return tags; }
        set { tags = value; }
    }
    private Ingredients[] Ingredients
    {
        get { return ingredients; }
        set { ingredients = value; }
    }

    //basic constructor for now
    public Recipe(string name, User owner, string description, double preparationTime, double cookingTime, double totalTime, string instructions, string[] tags, Ingredients[] ingredients)
    {
        this.name = name;
        this.owner = Owner;
        this.description = description;
        this.preparationTime = preparationTime;
        this.cookingTime = cookingTime;
        this.totalTime = totalTime;
        this.instructions = instructions;
        this.tags = tags;
        this.ingredients = ingredients;
    }
}