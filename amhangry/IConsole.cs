
public interface IConsole
{
    string Output { get; set; }

    string ReadLine();
    void WriteLine(string message);
}