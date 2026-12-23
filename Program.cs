using TaskTracker;

var manager = new TaskManager();
ITaskRepository storage = new StorageService("tasks.json");
var logger = new Logger("log.txt");
var reports = new ReportService();
manager.LoadTasks(storage.Load());
logger.Log("Program started.");
bool running = true;

while (running)
{
    Console.WriteLine("\n--- Task Tracker ---");
    Console.WriteLine("1. Add task");
    Console.WriteLine("2. View all tasks");
    Console.WriteLine("3. Search by ID");
    Console.WriteLine("4. Sort by due date");
    Console.WriteLine("5. Update task status");
    Console.WriteLine("6. Sort by priority (bubble sort)");
    Console.WriteLine("7. Export overdue/upcoming report");
    Console.WriteLine("8. Add bug task");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");

    string? choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                var task = new TaskItem();
                Console.Write("ID: ");
                task.Id = int.Parse(Console.ReadLine() ?? "");
                Console.Write("Title: ");
                task.Title = Console.ReadLine() ?? "";
                Console.Write("Due date (yyyy-mm-dd): ");
                task.DueDate = DateTime.Parse(Console.ReadLine() ?? "");
                Console.Write("Priority (0=Low, 1=Medium, 2=High): ");
                task.Priority = (Priority)int.Parse(Console.ReadLine() ?? "");
                Console.Write("Assignee: ");
                task.Assignee = Console.ReadLine() ?? "";
                manager.AddTask(task);
                Console.WriteLine("Task added.");
                storage.Save(manager.GetAllTasks());
                logger.Log($"Task created: ID {task.Id}, '{task.Title}'");
                break;

            case "2":
                foreach (var t in manager.GetAllTasks())
                    Console.WriteLine(t.GetSummary());
                break;

            case "3":
                Console.Write("Enter ID: ");
                var found = manager.FindById(int.Parse(Console.ReadLine() ?? ""));
                if (found == null)
                    Console.WriteLine("Task not found.");
                else
                    Console.WriteLine(found.GetSummary());
                break;

            case "4":
                foreach (var t in manager.SortByDueDate())
                    Console.WriteLine(t.GetSummary());
                break;

            case "5":
                Console.Write("Task ID: ");
                int updateId = int.Parse(Console.ReadLine() ?? "");
                Console.Write("New status (0=ToDo, 1=InProgress, 2=Done): ");
                var newStatus = (WorkStatus)int.Parse(Console.ReadLine() ?? "");
                if (manager.UpdateStatus(updateId, newStatus))
                {
                    storage.Save(manager.GetAllTasks());
                    logger.Log($"Status updated: ID {updateId} -> {newStatus}");
                    Console.WriteLine("Status updated.");
                }
                else
                    Console.WriteLine("Task not found.");
                break;

            case "6":
                foreach (var t in manager.BubbleSortByPriority())
                    Console.WriteLine(t.GetSummary());
                logger.Log("Tasks sorted by priority (bubble sort).");
                break;

            case "7":
                reports.ExportReport("report.txt", manager.GetOverdueTasks(), manager.GetUpcomingTasks(7));
                logger.Log("Report exported to report.txt.");
                Console.WriteLine("Report saved to report.txt.");
                break;

            case "8":
                var bug = new BugTask();
                Console.Write("ID: ");
                bug.Id = int.Parse(Console.ReadLine() ?? "");
                Console.Write("Title: ");
                bug.Title = Console.ReadLine() ?? "";
                Console.Write("Due date (yyyy-mm-dd): ");
                bug.DueDate = DateTime.Parse(Console.ReadLine() ?? "");
                Console.Write("Priority (0=Low, 1=Medium, 2=High): ");
                bug.Priority = (Priority)int.Parse(Console.ReadLine() ?? "");
                Console.Write("Assignee: ");
                bug.Assignee = Console.ReadLine() ?? "";
                Console.Write("Severity (Minor/Major/Critical): ");
                bug.Severity = Console.ReadLine() ?? "Minor";
                manager.AddTask(bug);
                Console.WriteLine("Bug task added.");
                storage.Save(manager.GetAllTasks());
                logger.Log($"Bug task created: ID {bug.Id}, '{bug.Title}'");
                break;

            case "0":
                logger.Log("Program exited.");
                running = false;
                break;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        logger.Log($"Error: {ex.Message}");
    }
}