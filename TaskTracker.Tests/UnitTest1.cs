using TaskTracker;

namespace TaskTracker.Tests;

public class TaskManagerTests
{
    private TaskItem MakeTask(int id, string title = "Test", int daysFromNow = 1, Priority priority = Priority.Low)
    {
        return new TaskItem
        {
            Id = id,
            Title = title,
            DueDate = DateTime.Today.AddDays(daysFromNow),
            Priority = priority,
            Assignee = "Sam"
        };
    }

    [Fact]
    public void AddTask_ValidTask_IsStored()
    {
        var manager = new TaskManager();
        manager.AddTask(MakeTask(1));

        Assert.Single(manager.GetAllTasks());
    }

    [Fact]
    public void AddTask_DuplicateId_ThrowsException()
    {
        var manager = new TaskManager();
        manager.AddTask(MakeTask(1));

        Assert.Throws<InvalidOperationException>(() => manager.AddTask(MakeTask(1)));
    }

    [Fact]
    public void FindById_ExistingId_ReturnsTask()
    {
        var manager = new TaskManager();
        manager.AddTask(MakeTask(5, "Find me"));

        var result = manager.FindById(5);

        Assert.NotNull(result);
        Assert.Equal("Find me", result!.Title);
    }

    [Fact]
    public void FindById_MissingId_ReturnsNull()
    {
        var manager = new TaskManager();

        Assert.Null(manager.FindById(99));
    }

    [Fact]
    public void SortByDueDate_ReturnsEarliestFirst()
    {
        var manager = new TaskManager();
        manager.AddTask(MakeTask(1, daysFromNow: 10));
        manager.AddTask(MakeTask(2, daysFromNow: 2));

        var sorted = manager.SortByDueDate();

        Assert.Equal(2, sorted[0].Id);
    }

    [Fact]
    public void BubbleSortByPriority_ReturnsHighestFirst()
    {
        var manager = new TaskManager();
        manager.AddTask(MakeTask(1, priority: Priority.Low));
        manager.AddTask(MakeTask(2, priority: Priority.High));

        var sorted = manager.BubbleSortByPriority();

        Assert.Equal(2, sorted[0].Id);
    }

    [Fact]
    public void UpdateStatus_ExistingTask_ChangesStatus()
    {
        var manager = new TaskManager();
        manager.AddTask(MakeTask(1));

        bool result = manager.UpdateStatus(1, WorkStatus.Done);

        Assert.True(result);
        Assert.Equal(WorkStatus.Done, manager.FindById(1)!.Status);
    }

    [Fact]
    public void Title_Empty_ThrowsException()
    {
        var task = new TaskItem();

        Assert.Throws<ArgumentException>(() => task.Title = "");
    }
}