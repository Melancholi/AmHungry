using System.ComponentModel;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace UserNameSpace
{
    // Getting user details front end
    // Confirm user data business end
    // add user database end


    //Maybe add password validation (minimum 10 letters, 1 number and one special character)

    public abstract class User
    {
        private string? _username;
        private string? _password;
        private byte[]? _salt;
        public string? Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Username must not be empty nor null");
                }
                if (value.Length <= 3)
                {
                    throw new ArgumentException("Username must be more than 3 character");
                }
                else if (value.Length >= 20)
                {
                    throw new ArgumentException("Username must be less than 20 characters");
                }
                //Need to add unique username validation somehow
                _username = value;
            }
        }

        private byte[] Salt
        {
            get { 
                if(_salt != null){
                    return _salt;
                } else {
                    throw new Exception("The _salt field is null!");
                }
            }
            set
            {
                _salt = value;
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
                    throw new ArgumentException("Password must be more than 5 characters");
                }
                else if (value.Length >= 20)
                {
                    throw new ArgumentException("Password must be less than 20 characters");
                }
                _password = GetPasswordHash(value);
            }
        }

        /// <summary>
        /// This method is to generate the password of the user instance from an hashing algorithm
        /// Additionally, fills the Salt proprety of the user instance for use by the MatchPasswords
        /// </summary>
        /// <param name="password"> The value to be transformed into an hash</param>
        /// <returns> Hashed password in string </returns>
        private string GetPasswordHash(string password)
        {
            byte[] salt = new byte[16];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
                Salt = salt;
            }
            int iterations = 100;
            Rfc2898DeriveBytes key = new Rfc2898DeriveBytes(password, salt, iterations);
            byte[] hash = key.GetBytes(32);
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// This method is to compare the password given to compare to the password field of this user instance
        /// </summary>
        /// <param name="password"> The value to be transformed into an hash and compared</param>
        /// <returns> true if it is equal to the field hashed, false if it is not the case or the parameter is null </returns>
        public bool MatchPasswords(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return false;
            }
            byte[] salt = Salt;
            int iterations = 100;
            Rfc2898DeriveBytes key = new Rfc2898DeriveBytes(password, salt, iterations);
            byte[] hash = key.GetBytes(32);
            return Convert.ToBase64String(hash).Equals(Password);
        }

        public User(string? username, string? password)
        {
            Username = username;
            Password = password;
        }
    }

    public class Member : User
    {

        private string? _profilePicture;
        private string? _userDescription;
        private List<Recipe>? _ownedRecipes;
        private List<Recipe>? _favoriteRecipes;
        private List<Recipe>? _recentRecipeSearches;

        public Member(string? username, string? password) : base(username, password)
        {
            _ownedRecipes = new List<Recipe>();
            _favoriteRecipes = new List<Recipe>();
            _recentRecipeSearches = new List<Recipe>();
            _profilePicture = "placeholder, this will be a default pfp.";
            _userDescription = "This user's description is empty. Update it to add information!";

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
                    throw new ArgumentException("Invalid user description must not be empty nor null");
                }
                if (value.Length >= 100)
                {
                    throw new ArgumentException("User Description must not be more than 100 characters");
                }
                _userDescription = value;
            }
        }

        public List<Recipe> OwnedRecipes
        {
            get
            {
                if(_ownedRecipes != null){
                    return _ownedRecipes;
                } else {
                    throw new Exception("The _ownedRecipes list field is null!");
                }
            }
            set
            {
                if (value is List<Recipe>)
                {
                    _ownedRecipes = value;
                }
                else
                {
                    throw new ArgumentException("Invalid type of value, must be a list of recipes");
                }
            }
        }

        public List<Recipe>? FavoriteRecipes
        {
            get { return _favoriteRecipes; }
            set
            {
                if (value is List<Recipe>)
                {
                    _favoriteRecipes = value;
                }
                else
                {
                    throw new ArgumentException("Invalid type of value, must be a list of recipes");
                }
            }
        }

        public List<Recipe>? RecentRecipeSearches
        {
            get { return _recentRecipeSearches; }
            set
            {
                if (value is List<Recipe>)
                {
                    _recentRecipeSearches = value;
                }
                else
                {
                    throw new ArgumentException("Invalid type of value, must be a list of recipes");
                }
            }
        }
        public string? ListFavorite()
        {
            if (_favoriteRecipes == null)
            {
                throw new ArgumentException("Empty favorite list");
            }
            string list = "";
            int index = 1;
            foreach (Recipe recipe in _favoriteRecipes)
            {
                list += "------------------\n\n";
                list += String.Format("Recipe",index);
                list += recipe + "\n";
                index++;
            }
            return list;
        }
        public string? ListOwnedRecipe()
        {
            if (_ownedRecipes == null)
            {
                throw new ArgumentException("Empty Owned Recipe List");
            }
            string list = "";
            int index = 1;
            foreach (Recipe recipe in _ownedRecipes)
            {
                list += "------------------\n\n";
                list += String.Format("Recipe",index);
                list += recipe + "\n";
                index++;
            }
            return list;
        }
        public string? ListRecentSearches()
        {
            if (_favoriteRecipes == null)
            {
                throw new ArgumentNullException("Empty Recent Searches list");
            } 
            if(_recentRecipeSearches != null){
                string list = "";
                int index = 1;
                foreach (Recipe recipe in _recentRecipeSearches)
                {
                    list += "------------------\n";
                    list += String.Format("Recipe {0}\n",index);
                    list += recipe + "\n";
                    index++;
                }
                return list;
            } else{
                throw new ArgumentNullException("The _recentRecipeSearhes field cannot be null!");
            }
            
        }
        public void addSearchRecipe(Recipe recipe)
        {
            if(_recentRecipeSearches != null){
                _recentRecipeSearches.RemoveAll(i => i.Equals(recipe));
                _recentRecipeSearches.Insert(0, recipe);
                while (_recentRecipeSearches.Count > 20)
                {
                    _recentRecipeSearches.RemoveAt(_recentRecipeSearches.Count - 1);
                }
            } else{
                throw new ArgumentNullException("The _recentRecipeSearches cannot be null!");
            }
        }

        public void addOwnedRecipe(Recipe recipe)
        {
            if(_ownedRecipes != null){
                if (_favoriteRecipes != null)
                {
                    foreach (Recipe ownedRecipe in _ownedRecipes)
                    {
                        if (ownedRecipe.Equals(recipe))
                        {
                            throw new ArgumentNullException("Recipe already exists in owned recipe list");
                        }
                    }
                }
                _ownedRecipes.Add(recipe);
            } else{
                throw new ArgumentNullException("The _ownedRecipes field cannot be null!");
            }
        }
        public void DeleteOwnedRecipe(int index)
        {
            if(_ownedRecipes != null){
                if (!_ownedRecipes[index].Equals(null)){
                    _ownedRecipes.RemoveAt(index);
                }
                else{
                    throw new ArgumentNullException(string.Format("{0} recipe at {1} is null", _ownedRecipes[index], index));
                }
            } else {
                throw new ArgumentNullException("The _ownedRecipes field is null!");
            }
            
        }
        public void RemoveFavorite(int index)
        {
            if(_favoriteRecipes != null){
                if (!_favoriteRecipes[index].Equals(null)){
                _favoriteRecipes.RemoveAt(index);
                }
                else{
                    throw new ArgumentNullException(string.Format("{0} recipe at {1} is null", _favoriteRecipes[index], index));
                }
            } else{
                throw new Exception("The _facoriteRecipes list field is null!");
            }
            
        }

        public override string ToString()
        {
            string builder = "Username: " + Username + "\n"
            + "Profile Picture: " + ProfilePicture + "\n"
            + "Description: " + UserDescription + "\n"
            + "Owned Recipes: \n";
            List<Recipe> ownedRecipes = OwnedRecipes;
            foreach (Recipe recipe in ownedRecipes)
            {
                builder += recipe.Name + "\n";
            }
            //Not sure if I should show the favourites. Might be a lil too private and shi
            return builder;
        }
    }

    public class Admin : User
    {
        public Admin(string? username, string? password) : base(username, password)
        {
            
        }
    }
}
