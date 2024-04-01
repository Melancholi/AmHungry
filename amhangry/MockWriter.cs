public class MockWriter: IConsole{
    
    public List<string> Outputs = new List<string>(); 
      public void WriteLine(string? message)
    {
        Console.WriteLine(message);
        Outputs.Add(message);
    }

}