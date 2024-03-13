public class ConsoleWriter : IConsole
{

    public string Output {get; set;}
    public string ReadLine()
    {
        return Console.ReadLine();
    }
    public void WriteLine(string message)
    {
        Output = message;
        Console.WriteLine(message);
    }
}