public class ConsoleWriter : IConsole
{

    public void WriteLine(string? message)
    {
        Console.WriteLine(message);
    }
}