namespace UserNameSpace
{
    // •	Unique username
    // •	Profile picture
    // •	Personal description(a blurb where they can describe themselves however they like)
    // •	Secret password
    // •	Ownership of the recipes created by this user
    // •	List of recipes this user put into their favorites

    public interface UserSkeleton
    {


        public string getName();
        public string getDesc();
        public List<Recipe> listRecipe();
        public string setPassword();
        public string setProfilePicture();

        public string? listFavorite();
        public void addFavRecipe(Recipe recipe);
        public void deleteRecipe(int index);
        public void removeFavorite(int index);

        public void deleteUser();

    }
    public class User : UserSkeleton
    {

        private string? _username;
        private string? _profilePicture;
        private string? _userDescription;
        private string? _password;
        private List<Recipe>? _ownedRecipes;
        private List<Recipe>? _favoriteRecipes;
        public string? Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Invalid username");
                }
                //Need to add unique username validation somehow
                _username = value;
            }
        }

        public string? ProfilePicture
        {
            get { return _profilePicture; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Invalid profile picture url");
                }

                _profilePicture = value;
            }
        }

        public string? UserDescription
        {
            get { return _userDescription; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Invalid user description");
                }

                _userDescription = value;
            }
        }

        public string? Password
        {
            get { return _password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Invalid password");
                }
                if (value.Length >= 5)
                {
                    throw new ArgumentException("Invalid username");
                }
                _password = value;
            }
        }

        public List<Recipe>? OwnedRecipes
        {
            get { return _ownedRecipes; }
            set { _ownedRecipes = value; }
        }

        public List<Recipe>? FavoriteRecipes
        {
            get { return _favoriteRecipes; }
            set { _favoriteRecipes = value; }
        }

        public string? listFavorite()
        {
            if (_favoriteRecipes == null)
            {
                throw new ArgumentException("Empty favorite list");
            }
            string list = "";
            foreach (Recipe recipe in _favoriteRecipes)
            {
                list += recipe + "\n";
            }
            return list;
        }
        public void addFavRecipe(Recipe recipe)
        {

        }
        public void deleteRecipe(int index)
        {

        }
        public void removeFavorite(int index)
        {

        }

        public string getName()
        {
            throw new NotImplementedException();
        }

        public string getDesc()
        {
            throw new NotImplementedException();
        }

        public List<Recipe> listRecipe()
        {
            throw new NotImplementedException();
        }

        public string setPassword()
        {
            throw new NotImplementedException();
        }

        public string setProfilePicture()
        {
            throw new NotImplementedException();
        }

        public void deleteUser()
        {
            throw new NotImplementedException();
        }

        public User(String username, String password)
        {
            if (username == null || password == null)
            {
                throw new ArgumentException("Invalid user authentication info, no identification can be null");
            }
            _username = username;
            _password = password;
        }

    }
}
