using System.Security.Cryptography;
using System.Text;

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
        public string? ListOwnedRecipe();
        public string? ListFavorite();
        public void AddFavRecipe(Recipe recipe);
        public void DeleteOwnedRecipe(int index);
        public void RemoveFavorite(int index);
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
                    throw new ArgumentException("Username must not be empty nor null");
                }
                if (value.Length <= 5)
                {
                    throw new ArgumentException("Username must be more than 5 characters ");
                }
                else if (value.Length >= 20)
                {
                    throw new ArgumentException("Username must be less than 20 characters ");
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
                    throw new ArgumentException("Invalid profile picture url ");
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
                    throw new ArgumentException("Invalid user description must not be empty nor null");
                }
                if (value.Length >= 100)
                {
                    throw new ArgumentException("User Description must not be more than 100 characters");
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
                    throw new ArgumentException("Invalid password must not be empty nor null");
                }
                if (value.Length <= 5)
                {
                    throw new ArgumentException("Password must be more than 5 characters ");
                }
                else if (value.Length >= 20)
                {
                    throw new ArgumentException("Password must be less than 20 characters ");
                }
                _password = GetPasswordHash(value);
            }
        }

        /// <summary>
        /// This method is to generate the password of the user instance from an hashing algorithm
        /// </summary>
        /// <param name="password"> The value to be transformed into an hash</param>
        /// <returns> Hashed password in string </returns>
        internal static string GetPasswordHash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] salt = new byte[16];
                using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
                {
                    rng.GetBytes(salt);
                }

                byte[] saltPassword = salt.Concat(Encoding.UTF8.GetBytes(password)).ToArray();
                byte[] hashPassword = sha256.ComputeHash(saltPassword);
                return Convert.ToBase64String(salt) + Convert.ToBase64String(hashPassword);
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

        public string? ListFavorite()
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
        public string? ListOwnedRecipe()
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
        public void AddFavRecipe(Recipe recipe)
        {

        }
        public void DeleteOwnedRecipe(int index)
        {

        }
        //Need to add verification for when list is empty
        public void RemoveFavorite(int index)
        {
            _ownedRecipes.RemoveAt(index);
        }


        public User(string? username, string? password)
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
