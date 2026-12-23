using System.Text.Json.Serialization;

namespace TaskTracker;

public enum Priority
{
    Low,
    Medium,
    High
}

public enum WorkStatus
{
    ToDo,
    InProgress,
    Done
}

[JsonDerivedType(typeof(TaskItem), "task")]
[JsonDerivedType(typeof(BugTask), "bug")]
public class TaskItem
{
    private string _title = "";

    public int Id { get; set; }

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Title cannot be empty.");
            _title = value;
        }
    }

    public string Description { get; set; } = "";
    public DateTime DueDate { get; set; }
    public Priority Priority { get; set; }
    public string Assignee { get; set; } = "";
    public WorkStatus Status { get; set; } = WorkStatus.ToDo;

    public virtual string GetSummary()
    {
        return $"{Id} | {Title} | {DueDate:yyyy-MM-dd} | {Priority} | {Assignee} | {Status}";
    }
}