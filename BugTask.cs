namespace TaskTracker;

public class BugTask : TaskItem
{
    public string Severity { get; set; } = "Minor";

    public override string GetSummary()
    {
        return "[BUG] " + base.GetSummary() + $" | Severity: {Severity}";
    }
}