using UserNameSpace;
using System.Reflection.Metadata;

public class Recipe
{
    //fields
    private string _name;
    private User _owner;
    private string _description;
    private double _preparationTime;
    private double _cookingTime;
    //private double _totalTime;
    private List<string> _instructions;
    private int _ratings;
    private string[] _tags;
    private Ingredients[] _ingredients;

    //properties
    public string Name
    {
        get { return _name; }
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
            if (value.Length > 30)
            {
                throw new ArgumentException("Name is too long");
            }

            _name = value;
        }
    }
    public User Owner
    {
        get { return _owner; }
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
            _owner = value;
        }
    }
    public string Description
    {
        get { return _description; }
        set
        {
            if (value.Length < 4)
            {
                throw new ArgumentException("Description is too short");
            }

            if (value.Length > 50)
            {
                throw new ArgumentException("Description is too long!");
            }

            _description = value;
        }
    }
    public double PreparationTime
    {
        get { return _preparationTime; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Preparation time cannot be 0 or negative");
            }

            if (value > 60)
            {
                throw new ArgumentException("Preparation time is too long. It exceeds an hour!");
            }
            _preparationTime = value;
        }
    }
    public double CookingTime
    {
        get { return _cookingTime; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Cooking time can't be negative");
            }

            if (value > 90)
            {
                throw new ArgumentException("Cooking time is way too long! It exceeds 90 mins");
            }

            _cookingTime = value;
        }
    }
    public double TotalTime
    {
        get { return _preparationTime + _cookingTime; }
    }
    public List<string> Instructions
    {
        get { return _instructions; }
        set
        {
            if (value == null || value.Count == 0)
            {
                throw new ArgumentException("Instructions can't be null or empty!");
            }

            //validate that each step isn't null/empty && isn't too short/long
            foreach (string step in value)
            {
                if (string.IsNullOrEmpty(step))
                {
                    throw new ArgumentException("A step in the instructions can't be null or empty!");
                }

                if (step.Length < 4)
                {
                    throw new ArgumentException("A step in the instruction is too short!");
                }
                //maximum length can be changed later
                if (step.Length > 300)
                {
                    throw new ArgumentException("A step in the instructions is too long!");
                }
            }
            _instructions = value;
        }
    }
    public int Ratings
    {
        get { return _ratings; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("Rating cant be negative");
            }

            if (value > 5)
            {
                throw new ArgumentException("Rating cant be above 5 stars");
            }
            _ratings = value;
        }
    }
    public string[] Tags
    {
        get { return _tags; }
        set { _tags = value; }
    }
    public Ingredients[] Ingredients
    {
        get { return _ingredients; }
        set { _ingredients = value; }
    }

    //basic constructor for now
    public Recipe(string name, User owner, string description, double preparationTime, double cookingTime, double totalTime, List<string> instructions, string[] tags, Ingredients[] ingredients)
    {

    }
}