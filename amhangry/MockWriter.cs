<<<<<<< HEAD
public class MockWriter : IConsole
{

    public string? Output {get; set;}
    public void WriteLine(string? message)
    {
        Output = message;
        Console.WriteLine(message);
    }
=======
public class MockWriter: IConsole{
    
    public List<string> Outputs = new List<string>(); 
      public void WriteLine(string? message)
    {
        Console.WriteLine(message);
        Outputs.Add(message);
    }

>>>>>>> 008a2c1be8a0227392b59fdb1d07fc8b5d4d5ae1
}