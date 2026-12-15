using TaskManager_new.Forms;
using TaskManager_new.Models;

namespace TaskManager.Tests;

[TestFixture]
[Category("Unit")]
public class TaskItemTests
{
    [Test]
    public void AssignId_SetsId()
    {
        var task = new SimpleTaskItem("Task", 3, null);
        task.AssignId(42);
        Assert.That(task.Id, Is.EqualTo(42));
    }

    [TestCase(0)]
    [TestCase(-3)]
    public void AssignId_RejectsNonPositiveValues(int id)
    {
        var task = new SimpleTaskItem("Task", 3, null);
        Assert.Throws<ArgumentOutOfRangeException>(() => task.AssignId(id));
    }

    [Test]
    public void SetDeadline_ControlsOverdueFlag()
    {
        var task = new SimpleTaskItem("Task", 3, null);

        Assert.That(task.IsOverdue, Is.False);

        task.SetDeadline(DateTime.Now.AddDays(-1));
        Assert.That(task.IsOverdue, Is.True);

        task.SetDeadline(DateTime.Now.AddDays(1));
        Assert.That(task.IsOverdue, Is.False);

        task.SetDeadline(null);
        Assert.That(task.IsOverdue, Is.False);
    }

    [Test]
    public void ChangeIsDone_FlipsStatus()
    {
        var task = new SimpleTaskItem("Task", 3, null);

        task.ChangeIsDone(true);
        Assert.That(task.IsDone, Is.True);

        task.ChangeIsDone(false);
        Assert.That(task.IsDone, Is.False);
    }

    [Test]
    public void NameSetter_TrimsAndValidates()
    {
        var task = new SimpleTaskItem("Task", 3, null);

        task.Name = "  New name  ";
        Assert.That(task.Name, Is.EqualTo("New name"));

        Assert.Throws<ArgumentException>(() => task.Name = "   ");
    }

    [Test]
    public void PrioritySetter_ClampsToValidRange()
    {
        var task = new SimpleTaskItem("Task", 3, null);

        task.Priority = 99;
        Assert.That(task.Priority, Is.EqualTo(5));

        task.Priority = -1;
        Assert.That(task.Priority, Is.EqualTo(1));
    }

    [Test]
    public void ToString_ContainsNamePriorityAndDeadline()
    {
        var task = new SimpleTaskItem("Pay bills", 3, new DateTime(2026, 12, 20));
        string text = task.ToString();

        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Contain("Pay bills"));
            Assert.That(text, Does.Contain("Приоритет: 3"));
            Assert.That(text, Does.Contain("20.12.2026"));
        });
    }

    [Test]
    public void ToString_MarksOverdue_UntilCompleted()
    {
        var task = new SimpleTaskItem("Late task", 3, DateTime.Now.AddDays(-1));
        Assert.That(task.ToString(), Does.Contain("[ПРОСРОЧЕНО]"));

        task.ChangeIsDone(true);
        Assert.That(task.ToString(), Does.Not.Contain("[ПРОСРОЧЕНО]"));
    }

    [Test]
    public void ToString_ShowsPlaceholder_WhenNoDeadline()
    {
        var task = new SimpleTaskItem("Task", 3, null);
        Assert.That(task.ToString(), Does.Contain("не указан"));
    }

    [Test]
    public void RecurringTask_ReturnsRepeatBadge()
    {
        var task = new RecurringTaskItem("Weekly", 2, null, 7);
        Assert.That(task.GetTaskBadge(), Is.EqualTo("[Повтор]"));
    }

    [Test]
    public void TotalCreatedCount_GrowsWithNewTasks()
    {
        int before = TaskItem.TotalCreatedCount;

        _ = new SimpleTaskItem("One", 1, null);
        _ = new RecurringTaskItem("Two", 1, null, 1);

        Assert.That(TaskItem.TotalCreatedCount, Is.EqualTo(before + 2));
    }

    [Test]
    public void GetCreatedSummary_ContainsCurrentCount()
    {
        Assert.That(TaskItem.GetCreatedSummary(),
            Does.Contain(TaskItem.TotalCreatedCount.ToString()));
    }

    [Test]
    public void ToString_UsesCurrentStatusStyle()
    {
        var task = new SimpleTaskItem("Styled", 3, null);
        var original = TaskItem.CurrentStatusStyle;

        try
        {
            var light = new LightThemeFactory().CreateStatusStyle();
            var dark = new DarkThemeFactory().CreateStatusStyle();

            TaskItem.CurrentStatusStyle = light;
            Assert.That(task.ToString(), Does.StartWith(light.FormatStatus(false)));

            TaskItem.CurrentStatusStyle = dark;
            Assert.That(task.ToString(), Does.StartWith(dark.FormatStatus(false)));
        }
        finally
        {
            TaskItem.CurrentStatusStyle = original;
        }
    }
}