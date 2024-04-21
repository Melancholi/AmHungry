using UserNameSpace;

public class Instruction
{
    public int InstructionId { get; set; }
    public string Step { get; set; }
    public int RecipeId { get; set; } // Foreign key to Recipe
    public Recipe Recipe { get; set; } // Navigation property

    
    private Instruction(){
        
    }
}