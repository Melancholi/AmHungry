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


        // public String getName();
        // public String getDesc();
        // public List listRecipe();
        //change into hash
        // public String setPassword();
        //public glob setProfilePicture();

        // public List listFavorite();
        // public void addFavRecipe(recipe);
        // public void deleteRecipe(index);
        // public void removeFavorite(index);
        // 
    }
    public class User : UserSkeleton
    {

        private String username;
        // private Glob profilePicture;
        private String userDescription;
        //private Hash? Password;
        private List<Recipe> ownedRecipes;
        private List<Recipe> favoriteRecipes;
        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        // public Glob ProfilePicture
        // {
        //     get { return profilePicture; }
        //     set { profilePicture = value; }
        // }

        public string UserDescription
        {
            get { return userDescription; }
            set { userDescription = value; }
        }

        // public Hash? Password
        // {
        //     get { return password; }
        //     set { password = value; }
        // }

        public List<Recipe> OwnedRecipes
        {
            get { return ownedRecipes; }
            set { ownedRecipes = value; }
        }

        public List<Recipe> FavoriteRecipes
        {
            get { return favoriteRecipes; }
            set { favoriteRecipes = value; }
        }

        // public List listFavorite();
        // public void addFavRecipe(recipe);
        // public void deleteRecipe(index);
        // public void removeFavorite(index);
        // public User(String username, String userDescription, String password)
        // {

        // }

    }
}
