namespace User
{
    // •	Unique username
    // •	Profile picture
    // •	Personal description(a blurb where they can describe themselves however they like)
    // •	Secret password
    // •	Ownership of the recipes created by this user
    // •	List of recipes this user put into their favorites

    public interface UserSkeleton
    {
        // public String username
        //public glob profilePicture
        //public userDescription
        //public Hash? Password
        //public list ownedRecipes
        //public list favoriteRecipes

        // public String getName();
        // public String getDesc();
        // public List listRecipe();
        // public String getName();

        // public List listFavorite();
        // public void addFavRecipe(recipe);
        // public void deleteRecipe(index);
        // public void removeFavorite(index);
    }
    public class User : UserSkeleton
    {

    }
}
