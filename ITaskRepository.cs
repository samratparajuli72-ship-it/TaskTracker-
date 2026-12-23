namespace TaskTracker;

public interface ITaskRepository
{
    void Save(List<TaskItem> tasks);
    List<TaskItem> Load();
}