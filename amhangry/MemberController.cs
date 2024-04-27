using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using UserNameSpace;


public class MemberController : UserController
{
    private List<Member>? _members;
    private Member? _currentMember;
    private IConsole _writer;
    private RecipeContext _context;

    /// <summary>
    /// This method is the controller of the class
    /// </summary>
    /// <param name="members">The members to be added to the database</param>
    public MemberController(List<Member> members, IConsole writer)
    {
        _members = members;
        _writer = writer;
    }

    public MemberController(RecipeContext recipeContext, IConsole writer)
    {
        _context = recipeContext;
        _writer = writer;
    }

    public IConsole Writer
    {
        get
        {
            return _writer;
        }
        set
        {
            _writer = value;
        }
    }

    /// <summary>
    /// Property of the members field
    /// </summary>
    public List<Member> Members
    {
        get
        {
            if (_members != null)
            {
                return _members;
            }
            else
            {
                throw new Exception("The members list is null!");
            }
        }
        set { _members = value; }
    }

    /// <summary>
    /// Property of the currentMember field
    /// </summary>
    public Member CurrentMember
    {
        get
        {
            if (_currentMember != null)
            {
                return _currentMember;
            }
            else
            {
                throw new Exception("The current member field is null!");
            }

        }
        set { _currentMember = value; }
    }

    public List<Member> GetAllMembersDB(){
        List<Member> allMembersDb = new List<Member>();
        allMembersDb = _context.Members
        .Include(m => m.OwnedRecipes)
        .Include(m => m.FavoriteRecipes)
        .Include(m => m.RecentRecipeSearches)
        .ToList();
        return allMembersDb;
    }

    /// <summary>
    /// Add a favorite recipe to this user's favorite's list.
    /// </summary>
    /// <param name="recipe">Recipe to be added to the list</param>
    /// <exception cref="ArgumentException">Exception is thrown is the recipe is alrd in the list</exception>
    public void AddFavRecipe(Recipe recipe)
    {
        if (_currentMember != null)
        {
            if (_currentMember.FavoriteRecipes != null)
            {
                foreach (FavoriteRecipe favRecipe in _currentMember.FavoriteRecipes)
                {
                    if (favRecipe.Recipe.Equals(recipe))
                    {
                        throw new ArgumentException("Recipe already exists in favorite list");
                    }
                }
            }
            if (_currentMember.FavoriteRecipes != null)
            {
                FavoriteRecipe favRecipe = new FavoriteRecipe();
                favRecipe.Recipe = recipe;
                _context.FavoriteRecipes.Add(favRecipe);
                _context.SaveChanges();
            }
            else
            {
                throw new ArgumentNullException("The current member FavoriteRecipes field cannot be null!");
            }
        }
        else
        {
            throw new Exception("The current member field is null!");
        }
    }

    /// <summary>
    /// This method creates a member
    /// </summary>
    /// <param name="username">The username of the potential member</param>
    /// <param name="password">The password of the potential member</param>
    public void CreateMember(string username, string password)
    {
        try
        {
            if (_members != null)
            {
                _members.Add(new Member(username, password));
                _writer.WriteLine("Member account created successfully!");
                _context.SaveChanges();
            }
            else
            {
                throw new ArgumentNullException("The members field cannot be null!");
            }

        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to create a member account");
            _writer.WriteLine(e.Message);
        }
    }

    /// <summary>
    /// This method 
    /// </summary>
    /// <param name="recipe"></param>
    /// <exception cref="ArgumentException"></exception>
    public void DeleteAFavRecipe(Recipe recipe)
    {
        if (_currentMember != null && _currentMember.FavoriteRecipes != null)
        {
            foreach (FavoriteRecipe favRecipe in _currentMember.FavoriteRecipes)
            {
                if (favRecipe.Recipe.Equals(recipe))
                {
                    throw new ArgumentException("Recipe already exists in favorite list");
                }
            }
        }
        if (_currentMember != null && _currentMember.FavoriteRecipes != null)
        {
            FavoriteRecipe removeFavRecipe = new FavoriteRecipe();
            removeFavRecipe.Recipe = recipe;
            _currentMember.FavoriteRecipes.Remove(removeFavRecipe);
        }
        else
        {
            throw new ArgumentNullException("The current member favoriteRecipes field cannot be null!");
        }
    }

    /// <summary>
    /// Delete this Member Account.
    /// </summary>
    public void DeleteMyAccount()
    {
        if (_members != null && _currentMember != null)
        {
            _members.Remove(_currentMember);
            _writer.WriteLine("Deleted your account successfully!"); //makes it so it logs out? or do it in another class
        }
        else
        {
            throw new ArgumentNullException("The members field or the current member is null!");
        }
    }

    /// <summary>
    /// Display the Favourite Recipe List.
    /// </summary>
    public void ListFavoriteRecipes()
    {
        // Console.Clear();
        if (_currentMember != null)
        {
            _writer.WriteLine(string.Format("\n------ Favorites of {0} ------\n", _currentMember.Username));
            Console.WriteLine(_currentMember.ListFavorite());
        }
        else
        {
            throw new ArgumentNullException("The current member field cannot be null!");
        }
    }

    /// <summary>
    /// Display the Owned Recipe List.
    /// </summary>
    public void ListOwnedRecipes()
    {
        Console.Clear();
        if (_currentMember != null)
        {
            Console.WriteLine(String.Format("\n------ Owned By {0} ------\n", _currentMember.Username));
            Console.WriteLine(_currentMember.ListOwnedRecipe());
        }
        else
        {
            throw new ArgumentNullException("The current member field cannot be null!");
        }
    }

    /// <summary>
    /// List the Recent Recipe List.
    /// </summary>
    public void ListRecentSearches()
    {
        Console.Clear();
        if (_currentMember != null)
        {
            Console.WriteLine(String.Format("\n------ Search History of {0} ------\n", _currentMember.Username));
            Console.WriteLine("-- Most Recent to Oldest --\n");
            Console.WriteLine(_currentMember.ListRecentSearches());
        }
        else
        {
            throw new ArgumentNullException("The current member field cannot be null!");
        }
    }

    //Remove user's personal description
    public void RemoveMemberDescription()
    {
        if (_currentMember != null)
        {
            _currentMember.UserDescription = "This user's description is empty. Update it to add information!"; //Change if description is silly.
            _writer.WriteLine("Removed the description successfully!");
        }
        else
        {
            throw new ArgumentNullException("The current member field cannot be null!");
        }
    }

    //Remove user's profile picture
    public void RemoveProfilePicture()
    {
        if (_currentMember != null)
        {
            _currentMember.ProfilePicture = "placeholder, this will be a default pfp."; //change this so it sets a default pfp.
            _writer.WriteLine("Removed the profile picture successfully!");
        }
        else
        {
            throw new ArgumentNullException("The current member field cannot be null!");
        }
    }

    /// <summary>
    /// Updates the member password.
    /// </summary>
    /// <param name="newPassword">new password to be changed</param>
    public void UpdatePassword(string newPassword)
    {
        try
        {
            if (_currentMember != null)
            {
                _currentMember.Password = newPassword;
                _writer.WriteLine("Password changed successfully! Do NOT share with anyone.");
            }
            else
            {
                throw new ArgumentNullException("The current member field cannot be null!");
            }
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update password");
            Console.WriteLine(e.Message);
        }
    }

    /// <summary>
    /// Update the member Profile picture=.
    /// </summary>
    /// <param name="newProfilePicture">New profile picture string</param>
    public void UpdateProfilePicture(string newProfilePicture)
    {
        try
        {
            if (_currentMember != null)
            {
                _currentMember.ProfilePicture = newProfilePicture;
                _writer.WriteLine("Updated the profile picture successfully!");
            }
            else
            {
                throw new ArgumentNullException("The current member field cannot be null!");
            }
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update profile picture");
            Console.WriteLine(e.Message);
        }
    }

    //Change user's personal description
    public void UpdateUserDescription(string newDescription)
    {
        try
        {
            if (_currentMember != null)
            {
                _currentMember.UserDescription = newDescription;
                _writer.WriteLine("Description updated successfully! Your new description is: ");
                _writer.WriteLine("' " + newDescription + " '");
            }
            else
            {
                throw new ArgumentNullException("The current member field cannot be null!");
            }
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update profile picture");
            Console.WriteLine(e.Message);
        }
    }

    /// <summary>
    /// This method verifies the login of the method
    /// </summary>
    /// <param name="username">The username of the member that wants to login</param>
    /// <param name="password">The password of the member that wants to login</param>
    /// <returns></returns>
    public bool VerifyLogin(string username, string password)
    {
        if (_members != null)
        {
            foreach (Member member in _members)
            {
                if (member.Username == username && member.MatchPasswords(password))
                {
                    _currentMember = member;
                    return true;
                }
            }
            return false;
        }
        else
        {
            throw new ArgumentNullException("The _members field cannot be null!");
        }
    }

    /// <summary>
    /// This method is used to check this member account Details.
    /// </summary>
    public void ViewMyAccountDetails()
    {
        Console.WriteLine(_currentMember);
        ConsoleWriter.ClearWithEnter();
    }


    //Database


    public void CreateMemberDB(string username, string password)
    {

    if (string.IsNullOrEmpty(username))
    {
        throw new ArgumentException("Username cannot be null or empty");
    }

    if (string.IsNullOrEmpty(password))
    {
        throw new ArgumentException("Password cannot be null or empty");
    }
        if (_context.Members.Any(m => m.Username == username))
    {
        throw new ArgumentException("Username is already taken");
    }
        Member memberToAdd = new Member(username, password);
        _context.Members.Add(memberToAdd);
        _currentMember = memberToAdd;
        _context.SaveChanges();
    }

    public bool VerifyLoginDB(string username, string password)
    {
        var member = _context.Members
            .AsEnumerable() 
            .FirstOrDefault(m => m.Username == username);
        //First or default returns the first element of the sequence 
        //or a default value (NULL in this case) if no element is found. 
        if (member == null)
        {
            return false;
        }
        else
        {   
            if(member.MatchPasswords(password))
            {
                _currentMember = _context.Members.Include(member => member.FavoriteRecipes)
                .Include(member => member.OwnedRecipes)
                .Include(member => member.RecentRecipeSearches)   
                .FirstOrDefault(m => m.Username == username);
                return true;
            } else
            {
                return false;
            }
        }
    }
    public void AddFavRecipeDb(Recipe recipe)
    {
        if (_currentMember != null)
        {
            if (_currentMember.FavoriteRecipes != null)
            {
                foreach (FavoriteRecipe favRecipe in _currentMember.FavoriteRecipes)
                {
                    if (favRecipe.Recipe.Equals(recipe))
                    {
                        throw new ArgumentException("Recipe already exists in favorite list");
                    }
                }
            }
            if (_currentMember.FavoriteRecipes != null)
            {
                FavoriteRecipe favRecipe = new FavoriteRecipe();
                favRecipe.Recipe = recipe;
                favRecipe.MemberId = _currentMember.MemberId;
                favRecipe.RecipeId = recipe.RecipeId;
                _context.FavoriteRecipes.Add(favRecipe);
                _context.SaveChanges();
            }
            else
            {
                throw new ArgumentNullException("The current member FavoriteRecipes field cannot be null!");
            }
        }
        else
        {
            throw new Exception("The current member field is null!");
        }
    }
    public void DeleteAFavRecipeDb(Recipe recipe)
    {
        if (_currentMember != null && _currentMember.FavoriteRecipes != null)
        {
            FavoriteRecipe removeFavRecipe = new FavoriteRecipe();
            removeFavRecipe.Recipe = recipe;
            _currentMember.FavoriteRecipes.Remove(removeFavRecipe);
            _context.SaveChanges();
        }
        else
        {
            throw new ArgumentNullException("The current member favoriteRecipes field cannot be null!");
        }
    }
    public void DeleteMyAccountDb()
    {
        if (_members != null && _currentMember != null)
        {
            _members.Remove(_currentMember);
            _context.Members.Remove(_currentMember);
            _context.SaveChanges();
            _writer.WriteLine("Deleted your account successfully!"); //makes it so it logs out? or do it in another class
        }
        else
        {
            throw new ArgumentNullException("The members field or the current member is null!");
        }
    }

    public void RemoveMemberDescriptionDb()
    {
        if (_currentMember != null)
        {
            _currentMember.UserDescription = "This user's description is empty. Update it to add information!"; //Change if description is silly.
            _context.SaveChanges();
            _writer.WriteLine("Removed the description successfully!");
        }
        else
        {
            throw new ArgumentNullException("The current member field cannot be null!");
        }
    }

    public void RemoveProfilePictureDb()
    {
        if (_currentMember != null)
        {
            _currentMember.ProfilePicture = "placeholder, this will be a default pfp."; //change this so it sets a default pfp.
            _context.SaveChanges();
            _writer.WriteLine("Removed the profile picture successfully!");
        }
        else
        {
            throw new ArgumentNullException("The current member field cannot be null!");
        }
    }

    public void UpdatePasswordDb(string newPassword)
    {
        try
        {
            if (_currentMember != null)
            {
                _currentMember.Password = newPassword;
                _context.SaveChanges();
                _writer.WriteLine("Password changed successfully! Do NOT share with anyone.");
            }
            else
            {
                throw new ArgumentNullException("The current member field cannot be null!");
            }
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update password");
            Console.WriteLine(e.Message);
        }
    }


    public void UpdateProfilePictureDb(string newProfilePicture, Member memberToUpdate)
    {
        try
        {
            if (memberToUpdate != null)
            {
                memberToUpdate.ProfilePicture = newProfilePicture;
                _context.SaveChanges();
                _writer.WriteLine("Updated the profile picture successfully!");
            }
            else
            {
                throw new ArgumentNullException("The current member field cannot be null!");
            }
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update profile picture");
            Console.WriteLine(e.Message);
        }
    }

    public void UpdateUserDescriptionDb(string newDescription)
    {
        try
        {
            if (_currentMember != null)
            {
                _currentMember.UserDescription = newDescription;
                _context.SaveChanges();
                _writer.WriteLine("Description updated successfully! Your new description is: ");
                _writer.WriteLine("' " + newDescription + " '");
            }
            else
            {
                throw new ArgumentNullException("The current member field cannot be null!");
            }
        }
        catch (ArgumentException e)
        {
            _writer.WriteLine("Unable to update profile picture");
            Console.WriteLine(e.Message);
        }

    }

    public Member GetMember(string username)
    {
        // Retrieve the member from the DbContext
        var member = _context.Members.Include(member => member.FavoriteRecipes)
        .Include(member => member.OwnedRecipes)
        .Include(member => member.RecentRecipeSearches)   
        .FirstOrDefault(m => m.Username == username);

        if (member == null)
        {
            throw new ArgumentException("A member with this username does not exist.");
        }

        return member;
    }
}

