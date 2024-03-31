public class ConsoleReader{

    public static string getValidString(List<string> options){
        string? input = "";
        bool isValidString = false;
        while(!isValidString){
            input = Console.ReadLine();
            if(!options.Contains(input)){
                Console.WriteLine("You have given an option that wasn't shown. Try again!");

            } else {
                isValidString = true;
            }
        }
        return input;
    }
}