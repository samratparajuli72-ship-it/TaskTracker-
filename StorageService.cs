using System.Text.Json;

namespace TaskTracker;

public class StorageService : ITaskRepository
{
    private readonly string _filePath;

    public StorageService(string filePath)
    {
        _filePath = filePath;
    }

    public void Save(List<TaskItem> tasks)
    {
        try
        {
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not save file: {ex.Message}");
        }
    }

    public List<TaskItem> Load()
    {
        if (!File.Exists(_filePath))
            return new List<TaskItem>();

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
        catch (JsonException)
        {
            Console.WriteLine("Data file is damaged. Starting with an empty list.");
            return new List<TaskItem>();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not read file: {ex.Message}");
            return new List<TaskItem>();
        }
    }
}