using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace UserNameSpace
{
    // •	Unique username DB PArt
    // •	Profile picture <-- work on later , user avalonia image class dotnet add package Avalonia
    // •	Personal description(a blurb where they can describe themselves however they like)
    // •	Secret password DB Part
    // •	Ownership of the recipes created by this user
    // •	List of recipes this user put into their favorites

    // Getting user details front end
    // Confirm user data business end
    // add user database end


    //Maybe add password validation (minimum 10 letters, 1 number and one special character)

    public interface UserSkeleton
    {
        public string? ListOwnedRecipe();
        public string? ListFavorite();
        public void AddFavRecipe(Recipe recipe);
        public void DeleteOwnedRecipe(int index);
        public void RemoveFavorite(int index);
    }
    public abstract class User : UserSkeleton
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
        /// </summary>
        /// <param name="password"> The value to be transformed into an hash</param>
        /// <returns> Hashed password in string </returns>
        private static string GetPasswordHash(string password)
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
        
        /// <summary>
        /// This method is to compare the password given to compare to the password field of this user instance
        /// </summary>
        /// <param name="password"> The value to be transformed into an hash and compared</param>
        /// <returns> true if it is equal to the field hashed, false if it is not the case or the parameter is null </returns>
        public bool MatchPasswords(string password){
            if(string.IsNullOrEmpty(password)){
                return false;
            }
            byte[] salt = Convert.FromBase64String(Password.Substring(0,24));

            using(SHA256 sha256 = SHA256.Create())
            {
                byte[] saltPassword = salt.Concat(Encoding.UTF8.GetBytes(password)).ToArray();
                byte[] hashPassword = sha256.ComputeHash(saltPassword);

                string passwordToMatch = Convert.ToBase64String(salt)+ Convert.ToBase64String(hashPassword);
                return passwordToMatch.Equals(Password);
            } 
        }

        public List<Recipe> OwnedRecipes
        {
            get
            {
                return _ownedRecipes;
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
        //Check for repeat of recipe
        public void AddFavRecipe(Recipe recipe)
        {
            if (_favoriteRecipes != null)
            {
                foreach (Recipe favRecipe in _favoriteRecipes)
                {
                    if (favRecipe.Equals(recipe))
                    {
                        throw new ArgumentException("Recipe already exists in favorite list");
                    }
                }
            }
            _favoriteRecipes.Add(recipe);
        }
        public void DeleteOwnedRecipe(int index)
        {
            if (!_ownedRecipes[index].Equals(null))
            {
                _ownedRecipes.RemoveAt(index);
            }
            else
            {
                throw new ArgumentNullException(string.Format("{0} recipe at {1} is null", _ownedRecipes[index], index));
            }
        }
        //Need to add verification for when list is empty
        public void RemoveFavorite(int index)
        {
            if (!_favoriteRecipes[index].Equals(null))
            {
                _favoriteRecipes.RemoveAt(index);
            }
            else
            {
                throw new ArgumentNullException(string.Format("{0} recipe at {1} is null", _favoriteRecipes[index], index));
            }
        }


        public User(string? username, string? password)
        {
            Username = username;
            Password = password;
        }

    }

    public class Member : User{
        public Member(string? username, string? password) : base(username, password)
        {
            //Will figure this out
        }

        public override string ToString()
        {
            string builder = "Username: " + Username + "\n"
            + "Profile Picture: " + ProfilePicture + "\n"
            + "Description: " + UserDescription + "\n"
            + "Owned Recipes: \n";
            List<Recipe> ownedRecipes = OwnedRecipes;
            foreach (Recipe recipe in ownedRecipes){
                builder += recipe.Name + "\n";
            }
            //Not sure if I should show the favourites. Might be a lil too private and shi
            return builder;
        }
    }

    public class Admin : User{
        public Admin(string? username, string? password) : base(username, password)
        {
            //Will figure this out
        }
    }
}
