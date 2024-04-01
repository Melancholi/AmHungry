public class MockWriter : IConsole
{

  public List<string> Outputs = new List<string>();

  public string this[int index]
  {
    get { return Outputs[index]; }
    set { Outputs[index] = value; }
  }
  public void WriteLine(string? message)
  {
    Console.WriteLine(message);
    Outputs.Add(message);
  }

}