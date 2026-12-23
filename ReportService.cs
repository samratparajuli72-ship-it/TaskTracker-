namespace TaskTracker;

public class ReportService
{
    public void ExportReport(string filePath, List<TaskItem> overdue, List<TaskItem> upcoming)
    {
        try
        {
            var lines = new List<string>
            {
                $"Task Report - {DateTime.Now:yyyy-MM-dd HH:mm}",
                "",
                "OVERDUE TASKS"
            };

            if (overdue.Count == 0)
                lines.Add("None");
            foreach (var t in overdue)
                lines.Add($"{t.Id} | {t.Title} | due {t.DueDate:yyyy-MM-dd} | {t.Priority} | {t.Assignee}");

            lines.Add("");
            lines.Add("UPCOMING TASKS (next 7 days)");

            if (upcoming.Count == 0)
                lines.Add("None");
            foreach (var t in upcoming)
                lines.Add($"{t.Id} | {t.Title} | due {t.DueDate:yyyy-MM-dd} | {t.Priority} | {t.Assignee}");

            File.WriteAllLines(filePath, lines);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not write report: {ex.Message}");
        }
    }
}