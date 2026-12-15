using Microsoft.EntityFrameworkCore;
using TaskManager_new.Data;
using TaskManager_new.Models;
using TaskManager_new.Repositories;
using TaskManager_new.Services;

namespace TaskManager.Tests;

[TestFixture]
[Category("Integration")]
public class EfTaskRepositoryPersistenceTests
{
    private static DbContextOptions<AppDbContext> CreateOptions(string dbName)
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
    }

    [Test]
    public void AddTask_PersistsAllFields_AcrossContexts()
    {
        var options = CreateOptions(nameof(AddTask_PersistsAllFields_AcrossContexts));
        var deadline = new DateTime(2026, 12, 20);
        int id;

        using (var context = new AppDbContext(options))
        {
            var task = new SimpleTaskItem("Pay bills", 4, deadline) { IsUrgent = true };
            new EfTaskRepository(context).AddTask(task);
            id = task.Id;
        }

        using var readContext = new AppDbContext(options);
        var loaded = readContext.Tasks.Single();

        Assert.Multiple(() =>
        {
            Assert.That(loaded.Id, Is.EqualTo(id).And.GreaterThan(0));
            Assert.That(loaded.Name, Is.EqualTo("Pay bills"));
            Assert.That(loaded.Priority, Is.EqualTo(4));
            Assert.That(loaded.Deadline, Is.EqualTo(deadline));
            Assert.That(loaded.IsUrgent, Is.True);
            Assert.That(loaded.IsDone, Is.False);
        });
    }

    [Test]
    public void RecurringTask_PersistsTypeAndRepeatInterval()
    {
        var options = CreateOptions(nameof(RecurringTask_PersistsTypeAndRepeatInterval));

        using (var context = new AppDbContext(options))
        {
            new EfTaskRepository(context).AddTask(
                new RecurringTaskItem("Weekly review", 4, null, 7));
        }

        using var readContext = new AppDbContext(options);
        var loaded = readContext.Tasks.Single();

        Assert.Multiple(() =>
        {
            Assert.That(loaded, Is.InstanceOf<RecurringTaskItem>());
            Assert.That(((RecurringTaskItem)loaded).RepeatInterval, Is.EqualTo(7));
            Assert.That(loaded.GetTaskBadge(), Is.EqualTo("[Повтор]"));
        });
    }

    [Test]
    public void DeleteTask_RemovesRowFromStore()
    {
        var options = CreateOptions(nameof(DeleteTask_RemovesRowFromStore));
        int id;

        using (var context = new AppDbContext(options))
        {
            var repository = new EfTaskRepository(context);
            var task = new SimpleTaskItem("Remove me", 2, null);
            repository.AddTask(task);
            id = task.Id;
            Assert.That(repository.DeleteTask(id), Is.True);
        }

        using var readContext = new AppDbContext(options);
        Assert.That(readContext.Tasks.ToList(), Is.Empty);
    }

    [Test]
    public void ToggleAndDelete_MissingId_ReturnNullOrFalse()
    {
        var options = CreateOptions(nameof(ToggleAndDelete_MissingId_ReturnNullOrFalse));
        using var context = new AppDbContext(options);
        var repository = new EfTaskRepository(context);

        Assert.Multiple(() =>
        {
            Assert.That(repository.ToggleTask(12345), Is.Null);
            Assert.That(repository.DeleteTask(12345), Is.False);
        });
    }

    [Test]
    public void GetAllTasks_ReturnsDetachedCopies()
    {
        var options = CreateOptions(nameof(GetAllTasks_ReturnsDetachedCopies));

        using (var context = new AppDbContext(options))
        {
            var repository = new EfTaskRepository(context);
            repository.AddTask(new SimpleTaskItem("Original", 2, null));

            var loaded = repository.GetAllTasks().Single();
            loaded.Name = "Changed in UI";
        }

        using var readContext = new AppDbContext(options);
        Assert.That(readContext.Tasks.Single().Name, Is.EqualTo("Original"));
    }

    [Test]
    public void ServiceWithEf_DeleteRaisesEventAndWritesAudit()
    {
        var options = CreateOptions(nameof(ServiceWithEf_DeleteRaisesEventAndWritesAudit));
        using var context = new AppDbContext(options);
        var logger = new AuditSystem();
        var service = new TaskService(new EfTaskRepository(context), logger);
        var task = new SimpleTaskItem("Remove me", 2, null);
        service.AddTask(task);

        TaskChangedEventArgs? change = null;
        service.TaskChanged += (_, args) => change = args;

        bool deleted = service.DeleteTask(task.Id);

        Assert.Multiple(() =>
        {
            Assert.That(deleted, Is.True);
            Assert.That(change, Is.Not.Null);
            Assert.That(change!.Action, Is.EqualTo("Удалена"));
            Assert.That(logger.GetRecords().Last(),
                Does.Contain("Удалена задача: Remove me"));
        });

        using var readContext = new AppDbContext(options);
        Assert.That(readContext.Tasks.ToList(), Is.Empty);
    }

    [Test]
    public void ProxyWithEf_DeniesDeleteInUserModeAndAllowsInAdminMode()
    {
        var options = CreateOptions(nameof(ProxyWithEf_DeniesDeleteInUserModeAndAllowsInAdminMode));
        using var context = new AppDbContext(options);
        var inner = new EfTaskRepository(context);
        var proxy = new ProtectedTaskRepositoryProxy(inner);
        var task = new SimpleTaskItem("Protected", 2, null);
        inner.AddTask(task);

        bool original = AppConfig.Instance.IsAdminMode;
        try
        {
            AppConfig.Instance.IsAdminMode = false;
            bool denied = proxy.DeleteTask(task.Id);

            AppConfig.Instance.IsAdminMode = true;
            bool allowed = proxy.DeleteTask(task.Id);

            Assert.Multiple(() =>
            {
                Assert.That(denied, Is.False);
                Assert.That(allowed, Is.True);
            });
        }
        finally
        {
            AppConfig.Instance.IsAdminMode = original;
        }

        using var readContext = new AppDbContext(options);
        Assert.That(readContext.Tasks.ToList(), Is.Empty);
    }
}