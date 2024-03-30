using UserNameSpace;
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
    private List<string> _tags;
    private List<Ingredient> _ingredientsList;
    private int _servings;
    //properties with validations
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
    public double TotalTime()
    {
        return _preparationTime + _cookingTime;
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
            if (value == null)
            {
                throw new ArgumentException("Description can't be null");
            }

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
    public List<string> Tags
    {
        get { return _tags; }
        set
        {

            if (value == null || value.Count() == 0)
            {
                throw new ArgumentException("The list of Tags can't be null or 0");
            }

            //check if there's a tag in the list that's null/empty && too short/long
            foreach (string tag in value)
            {
                if (string.IsNullOrEmpty(tag))
                {
                    throw new ArgumentException("Tag can't be null or empty");
                }

                if (tag.Length < 3)
                {
                    throw new ArgumentException("Tag's name is too short");
                }

                if (tag.Length > 20)
                {
                    throw new ArgumentException("Tag's name is too long");
                }
            }

            _tags = value;
        }
    }
    public List<Ingredient> IngredientsList
    {
        get { return _ingredientsList; }
        set
        {

            if (value == null || value.Count == 0)
            {
                throw new ArgumentException("The list of ingredients can't be null or empty");
            }
            //check if there's a null in the list.
            foreach (Ingredient ingredient in value)
            {
                if (ingredient == null)
                {
                    throw new ArgumentException("The list contains a null");
                }
            }
            _ingredientsList = value;
        }
    }

    public int Servings
    {
        get { return _servings; }
        set
        {
            if (value == null || value == 0)
            {
                throw new ArgumentException("The serving can't be null or empty");
            }

            if (value < 0)
            {
                throw new ArgumentException("The serving can't be negative!");
            }
            _servings = value;
        }
    }

    public Recipe(string name, User owner, string description, double preparationTime, double cookingTime, List<string> instructions, List<string> tags, List<Ingredient> ingredientsList, int servings)
    {
        Name = name;
        Owner = owner;
        Description = description;
        PreparationTime = preparationTime;
        CookingTime = cookingTime;
        Instructions = instructions;
        Tags = tags;
        IngredientsList = ingredientsList;
        Servings = servings;

    }
    //To add tests to
    public override bool Equals(object? obj)
    {
        if (obj == null || obj is not Recipe)
        {
            return false;
        }
        else
        {
            return Equals((Recipe)obj);
        }
    }
    public bool Equals(Recipe otherRecipe)
    {
        return _name == otherRecipe._name &&
               _description == otherRecipe._description &&
               _preparationTime == otherRecipe._preparationTime &&
               _cookingTime == otherRecipe._cookingTime &&
               _instructions.SequenceEqual(otherRecipe._instructions) &&
               _ratings == otherRecipe._ratings &&
               _tags.SequenceEqual(otherRecipe._tags) &&
               _ingredientsList.SequenceEqual(otherRecipe._ingredientsList) &&
               _servings == otherRecipe._servings;
    }
}