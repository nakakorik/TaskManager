using TaskManager_new.Models;
using TaskManager_new.Repositories;
using TaskManager_new.Services;

namespace TaskManager.Tests;

[TestFixture]
[Category("EndToEnd")]
public class TaskManagerEndToEndTests
{
    [Test]
    public void TaskWorkflow_AddsFiltersCompletesAndSummarizesTasks()
    {
        var repository = new InMemoryTaskRepository();
        var logger = new AuditSystem();
        var service = new TaskService(repository, logger);
        var events = new List<string>();
        service.TaskChanged += (_, args) => events.Add(args.Action);
        var processor = new TaskViewProcessor();
        var urgentTask = new SimpleTaskItem("Urgent report", 5, DateTime.Now.AddDays(-1))
        {
            isUrgent = true
        };
        var recurringTask = new RecurringTaskItem("Weekly review", 4, null, 7);

        service.AddTask(urgentTask);
        service.AddTask(recurringTask);
        processor.SetFilterStrategy(new ImportantPendingFilterStrategy());
        processor.SetSortStrategy(new NameSortStrategy());
        var importantPending = processor.Process(service.GetAllTasks());

        bool completed = service.ToggleDone(recurringTask.Id);
        processor.SetFilterStrategy(new CompletedTasksFilterStrategy());
        var completedTasks = processor.Process(service.GetAllTasks());
        var statistics = new TaskStatisticsCalculator();
        statistics.Calculate(service.GetAllTasks());

        Assert.Multiple(() =>
        {
            Assert.That(importantPending.Select(task => task.Name),
                Is.EqualTo(new[] { "Urgent report", "Weekly review" }));
            Assert.That(completed, Is.True);
            Assert.That(completedTasks.Select(task => task.Name),
                Is.EqualTo(new[] { "Weekly review" }));
            Assert.That(statistics.TotalCount, Is.EqualTo(2));
            Assert.That(statistics.CompletedCount, Is.EqualTo(1));
            Assert.That(statistics.PendingCount, Is.EqualTo(1));
            Assert.That(statistics.HighPriorityCount, Is.EqualTo(2));
            Assert.That(statistics.OverdueCount, Is.EqualTo(1));
            Assert.That(logger.GetRecords(), Has.Count.EqualTo(3));
            Assert.That(events, Is.EqualTo(new[] { "Добавлена", "Добавлена", "Выполнена" }));
        });
    }
}
