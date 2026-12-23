namespace TaskTracker;

public class Logger
{
    private readonly string _filePath;

    public Logger(string filePath)
    {
        _filePath = filePath;
    }

    public void Log(string message)
    {
        try
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
            File.AppendAllText(_filePath, line + Environment.NewLine);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not write log: {ex.Message}");
        }
    }
}