using Microsoft.EntityFrameworkCore;
using TaskManager_new.Data;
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
            IsUrgent = true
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

    [Test]
    public void AdminWorkflow_DeleteAndViewStayConsistentAcrossAllLayers()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(nameof(AdminWorkflow_DeleteAndViewStayConsistentAcrossAllLayers))
            .Options;
        using var context = new AppDbContext(options);
        var repository = new ProtectedTaskRepositoryProxy(new EfTaskRepository(context));
        var logger = new AuditSystem();
        var service = new TaskService(repository, logger);
        var events = new List<string>();
        service.TaskChanged += (_, args) => events.Add(args.Action);
        var processor = new TaskViewProcessor();
        var statistics = new TaskStatisticsCalculator();

        var urgent = new SimpleTaskItem("Urgent report", 5, DateTime.Now.AddDays(-1))
        {
            IsUrgent = true
        };
        var simple = new SimpleTaskItem("Buy milk", 2, null);
        var recurring = new RecurringTaskItem("Weekly review", 4, null, 7);
        service.AddTask(urgent);
        service.AddTask(simple);
        service.AddTask(recurring);

        bool originalAdminMode = AppConfig.Instance.IsAdminMode;
        bool denied, allowed, completed;
        try
        {
            AppConfig.Instance.IsAdminMode = false;
            denied = service.DeleteTask(simple.Id);

            AppConfig.Instance.IsAdminMode = true;
            allowed = service.DeleteTask(simple.Id);
            completed = service.ToggleDone(urgent.Id);
        }
        finally
        {
            AppConfig.Instance.IsAdminMode = originalAdminMode;
        }

        processor.SetFilterStrategy(new CompletedTasksFilterStrategy());
        var doneView = processor.Process(service.GetAllTasks());
        processor.SetFilterStrategy(new PendingTasksFilterStrategy());
        var pendingView = processor.Process(service.GetAllTasks());
        statistics.Calculate(service.GetAllTasks());

        Assert.Multiple(() =>
        {
            Assert.That(denied, Is.False);
            Assert.That(allowed, Is.True);
            Assert.That(completed, Is.True);
            Assert.That(doneView.Select(t => t.Name),
                Is.EqualTo(new[] { "Urgent report" }));
            Assert.That(pendingView.Select(t => t.Name),
                Is.EqualTo(new[] { "Weekly review" }));
            Assert.That(statistics.TotalCount, Is.EqualTo(2));
            Assert.That(statistics.CompletedCount, Is.EqualTo(1));
            Assert.That(statistics.HighPriorityCount, Is.EqualTo(2));
            Assert.That(statistics.OverdueCount, Is.EqualTo(0));
            Assert.That(statistics.CompletionPercentage, Is.EqualTo(50.0).Within(0.001));
            Assert.That(events, Is.EqualTo(new[]
                { "Добавлена", "Добавлена", "Добавлена", "Удалена", "Выполнена" }));
            Assert.That(logger.GetRecords(), Has.Count.EqualTo(5));
            Assert.That(logger.GetRecords()[4],
                Does.Contain("Выполнена: Urgent report"));
        });

        using var checkContext = new AppDbContext(options);
        var stored = checkContext.Tasks.ToList();
        Assert.Multiple(() =>
        {
            Assert.That(stored, Has.Count.EqualTo(2));
            Assert.That(stored.Single(t => t.Name == "Urgent report").IsDone, Is.True);
            Assert.That(stored.Single(t => t.Name == "Urgent report").IsUrgent, Is.True);
        });
    }
}