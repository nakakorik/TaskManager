using TaskManager_new.Models;
using TaskManager_new.Services;

namespace TaskManager.Tests;

[TestFixture]
[Category("Unit")]
public class TaskItemAndStatisticsTests
{
    [Test]
    public void Name_TrimsSurroundingWhitespace()
    {
        var task = new SimpleTaskItem("  Write tests  ", 3, null);

        Assert.That(task.Name, Is.EqualTo("Write tests"));
    }

    [Test]
    public void Name_RejectsWhitespaceOnlyValue()
    {
        Assert.Throws<ArgumentException>(() => new SimpleTaskItem("   ", 3, null));
    }

    [Test]
    public void Priority_ClampsValuesBelowMinimum()
    {
        var task = new SimpleTaskItem("Task", 0, null);

        Assert.That(task.Priority, Is.EqualTo(1));
    }

    [Test]
    public void Priority_ClampsValuesAboveMaximum()
    {
        var task = new SimpleTaskItem("Task", 8, null);

        Assert.That(task.Priority, Is.EqualTo(5));
    }

    [Test]
    public void RecurringTask_ClampsRepeatIntervalToOne()
    {
        var task = new RecurringTaskItem("Task", 2, null, 0);

        Assert.That(task.RepeatInterval, Is.EqualTo(1));
    }

    [Test]
    public void SimpleTask_ReturnsUrgentBadgeWhenMarkedUrgent()
    {
        var task = new SimpleTaskItem("Task", 2, null) { isUrgent = true };

        Assert.That(task.GetTaskBadge(), Is.EqualTo("[СРОЧНО]"));
    }

    [Test]
    public void SimpleTask_ReturnsNormalBadgeByDefault()
    {
        var task = new SimpleTaskItem("Task", 2, null);

        Assert.That(task.GetTaskBadge(), Is.EqualTo("[Обычная]"));
    }

    [Test]
    public void IsOverdue_IsTrueForAnIncompleteTaskPastItsDeadline()
    {
        var task = new SimpleTaskItem("Task", 2, DateTime.Now.AddDays(-1));

        Assert.That(task.IsOverdue, Is.True);
    }

    [Test]
    public void IsOverdue_IsFalseForACompletedTaskPastItsDeadline()
    {
        var task = new SimpleTaskItem("Task", 2, DateTime.Now.AddDays(-1));
        task.ChangeIsDone(true);

        Assert.That(task.IsOverdue, Is.False);
    }

    [Test]
    public void Statistics_CalculatesCountsOverdueAndCompletionPercentage()
    {
        var tasks = new TaskItem[]
        {
            new SimpleTaskItem("Done", 5, DateTime.Now.AddDays(-1)),
            new SimpleTaskItem("Overdue", 4, DateTime.Now.AddDays(-1)),
            new SimpleTaskItem("Pending", 2, null)
        };
        tasks[0].ChangeIsDone(true);
        var calculator = new TaskStatisticsCalculator();

        calculator.Calculate(tasks);

        Assert.Multiple(() =>
        {
            Assert.That(calculator.TotalCount, Is.EqualTo(3));
            Assert.That(calculator.CompletedCount, Is.EqualTo(1));
            Assert.That(calculator.PendingCount, Is.EqualTo(2));
            Assert.That(calculator.HighPriorityCount, Is.EqualTo(2));
            Assert.That(calculator.OverdueCount, Is.EqualTo(1));
            Assert.That(calculator.CompletionPercentage, Is.EqualTo(100.0 / 3).Within(0.001));
        });
    }
}
