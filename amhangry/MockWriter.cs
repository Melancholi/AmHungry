public class MockWriter : IConsole
{

    public string? Output {get; set;}
    public void WriteLine(string? message)
    {
        Output = message;
        Console.WriteLine(message);
    }
}