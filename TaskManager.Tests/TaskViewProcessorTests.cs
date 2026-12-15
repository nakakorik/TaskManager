using TaskManager_new.Models;
using TaskManager_new.Services;

namespace TaskManager.Tests;

[TestFixture]
[Category("Unit")]
public class TaskViewProcessorTests
{
    private static SimpleTaskItem MakeTask(
        string name, int priority, bool done = false)
    {
        var task = new SimpleTaskItem(name, priority, null);
        if (done) task.ChangeIsDone(true);
        return task;
    }

    [Test]
    public void AllTasksFilter_ReturnsEverything()
    {
        var tasks = new[] { MakeTask("A", 1), MakeTask("B", 5, done: true) };
        var result = new AllTasksFilterStrategy().Filter(tasks);
        Assert.That(result.Count(), Is.EqualTo(2));
    }

    [Test]
    public void CompletedFilter_ReturnsOnlyDone()
    {
        var tasks = new[] { MakeTask("A", 1), MakeTask("B", 5, done: true) };
        var result = new CompletedTasksFilterStrategy().Filter(tasks);
        Assert.That(result.Select(t => t.Name), Is.EqualTo(new[] { "B" }));
    }

    [Test]
    public void PendingFilter_ReturnsOnlyNotDone()
    {
        var tasks = new[] { MakeTask("A", 1), MakeTask("B", 5, done: true) };
        var result = new PendingTasksFilterStrategy().Filter(tasks);
        Assert.That(result.Select(t => t.Name), Is.EqualTo(new[] { "A" }));
    }

    [Test]
    public void HighPriorityFilter_ReturnsPriorityFourAndFive()
    {
        var tasks = new[]
        {
            MakeTask("P1", 1), MakeTask("P3", 3), MakeTask("P4", 4), MakeTask("P5", 5)
        };
        var result = new HighPriorityFilterStrategy().Filter(tasks);
        Assert.That(result.Select(t => t.Name), Is.EqualTo(new[] { "P4", "P5" }));
    }

    [Test]
    public void ImportantPendingFilter_ReturnsNotDoneWithPriorityAtLeastThree()
    {
        var tasks = new[]
        {
            MakeTask("DoneHigh", 5, done: true),
            MakeTask("Pending3", 3),
            MakeTask("Pending2", 2),
            MakeTask("Pending5", 5)
        };
        var result = new ImportantPendingFilterStrategy().Filter(tasks);
        Assert.That(result.Select(t => t.Name),
            Is.EqualTo(new[] { "Pending3", "Pending5" }));
    }

    [Test]
    public void StatusPrioritySort_PutsPendingFirstThenPriorityDescending()
    {
        var tasks = new[]
        {
            MakeTask("DoneHigh", 5, done: true),
            MakeTask("PendingLow", 1),
            MakeTask("PendingHigh", 4)
        };
        var result = new StatusPrioritySortStrategy().Sort(tasks);
        Assert.That(result.Select(t => t.Name),
            Is.EqualTo(new[] { "PendingHigh", "PendingLow", "DoneHigh" }));
    }

    [Test]
    public void CreatedDateSort_OrdersFromNewestToOldest()
    {
        var tasks = new[]
        {
            MakeTask("First", 1), MakeTask("Second", 1), MakeTask("Third", 1)
        };
        var result = new CreatedDateSortStrategy().Sort(tasks).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(result, Has.Count.EqualTo(3));
            Assert.That(result.Select(t => t.CreatedAt), Is.Ordered.Descending);
        });
    }

    [Test]
    public void NameSort_IsAlphabeticalAndCaseInsensitive()
    {
        var tasks = new[]
        {
            MakeTask("banana", 1), MakeTask("Apple", 1), MakeTask("cherry", 1)
        };
        var result = new NameSortStrategy().Sort(tasks);
        Assert.That(result.Select(t => t.Name),
            Is.EqualTo(new[] { "Apple", "banana", "cherry" }));
    }

    [Test]
    public void Process_AppliesFilterThenSort()
    {
        var processor = new TaskViewProcessor();
        processor.SetFilterStrategy(new PendingTasksFilterStrategy());
        processor.SetSortStrategy(new NameSortStrategy());

        var tasks = new[]
        {
            MakeTask("Zulu", 2), MakeTask("Done", 5, done: true), MakeTask("Alpha", 1)
        };
        var result = processor.Process(tasks);

        Assert.That(result.Select(t => t.Name),
            Is.EqualTo(new[] { "Alpha", "Zulu" }));
    }

    [Test]
    public void Process_NullTasks_ReturnsEmptyList()
    {
        var result = new TaskViewProcessor().Process(null!);
        Assert.That(result, Is.Empty);
    }

    [Test]
    public void SetFilterStrategy_Null_Throws()
    {
        var processor = new TaskViewProcessor();
        Assert.Throws<ArgumentNullException>(
            () => processor.SetFilterStrategy(null!));
    }

    [Test]
    public void SetSortStrategy_Null_Throws()
    {
        var processor = new TaskViewProcessor();
        Assert.Throws<ArgumentNullException>(
            () => processor.SetSortStrategy(null!));
    }

    [Test]
    public void Iterator_EmptyList_HasNextFalseAndNextThrows()
    {
        var iterator = new TaskListIterator(new List<TaskItem>());

        Assert.That(iterator.HasNext(), Is.False);
        Assert.Throws<InvalidOperationException>(() => iterator.Next());
    }

    [Test]
    public void Iterator_TraversesAllItemsThenThrows()
    {
        var iterator = new TaskListIterator(new List<TaskItem>
        {
            MakeTask("A", 1), MakeTask("B", 2)
        });

        Assert.That(iterator.Next().Name, Is.EqualTo("A"));
        Assert.That(iterator.Next().Name, Is.EqualTo("B"));
        Assert.That(iterator.HasNext(), Is.False);
        Assert.Throws<InvalidOperationException>(() => iterator.Next());
    }

    [Test]
    public void Iterator_NullCollection_TreatedAsEmpty()
    {
        var iterator = new TaskListIterator(null!);
        Assert.That(iterator.HasNext(), Is.False);
    }
}