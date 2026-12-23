namespace TaskTracker;

public class TaskManager
{
    private readonly List<TaskItem> _tasks = new();

    public void AddTask(TaskItem task)
    {
        if (_tasks.Any(t => t.Id == task.Id))
            throw new InvalidOperationException("A task with this ID already exists.");

        _tasks.Add(task);
    }

    public List<TaskItem> GetAllTasks()
    {
        return new List<TaskItem>(_tasks);
    }

    public TaskItem? FindById(int id)
    {
        foreach (var task in _tasks)
        {
            if (task.Id == id)
                return task;
        }
        return null;
    }

    public List<TaskItem> SortByDueDate()
    {
        var sorted = new List<TaskItem>(_tasks);
        sorted.Sort((a, b) => a.DueDate.CompareTo(b.DueDate));
        return sorted;
    }

    public List<TaskItem> BubbleSortByPriority()
    {
        var list = new List<TaskItem>(_tasks);

        for (int i = 0; i < list.Count - 1; i++)
        {
            for (int j = 0; j < list.Count - i - 1; j++)
            {
                if (list[j].Priority < list[j + 1].Priority)
                {
                    var temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }
        return list;
    }

    public List<TaskItem> GetOverdueTasks()
    {
        return _tasks
            .Where(t => t.DueDate.Date < DateTime.Today && t.Status != WorkStatus.Done)
            .OrderBy(t => t.DueDate)
            .ToList();
    }

    public List<TaskItem> GetUpcomingTasks(int days)
    {
        DateTime limit = DateTime.Today.AddDays(days);
        return _tasks
            .Where(t => t.DueDate.Date >= DateTime.Today && t.DueDate.Date <= limit && t.Status != WorkStatus.Done)
            .OrderBy(t => t.DueDate)
            .ToList();
    }

    public void LoadTasks(List<TaskItem> tasks)
    {
        _tasks.Clear();
        _tasks.AddRange(tasks);
    }

    public bool UpdateStatus(int id, WorkStatus newStatus)
    {
        var task = FindById(id);
        if (task == null)
            return false;

        task.Status = newStatus;
        return true;
    }
}