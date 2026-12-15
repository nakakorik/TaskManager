using TaskManager_new.Models;
using TaskManager_new.Repositories;
using TaskManager_new.Services;

namespace TaskManager.Tests;

[TestFixture]
[Category("Unit")]
public class InMemoryRepositoryTests
{
    [Test]
    public void AddTask_AssignsSequentialIds()
    {
        var repository = new InMemoryTaskRepository();
        var first = new SimpleTaskItem("A", 1, null);
        var second = new SimpleTaskItem("B", 1, null);

        repository.AddTask(first);
        repository.AddTask(second);

        Assert.Multiple(() =>
        {
            Assert.That(first.Id, Is.EqualTo(1));
            Assert.That(second.Id, Is.EqualTo(2));
        });
    }

    [Test]
    public void AddTask_KeepsAlreadyAssignedId()
    {
        var repository = new InMemoryTaskRepository();
        var task = new SimpleTaskItem("A", 1, null);
        task.AssignId(77);

        repository.AddTask(task);

        Assert.That(task.Id, Is.EqualTo(77));
    }

    [Test]
    public void AddTask_Null_Throws()
    {
        var repository = new InMemoryTaskRepository();
        Assert.Throws<ArgumentNullException>(() => repository.AddTask(null!));
    }

    [Test]
    public void DeleteTask_Existing_RemovesAndReturnsTrue()
    {
        var repository = new InMemoryTaskRepository();
        var task = new SimpleTaskItem("A", 1, null);
        repository.AddTask(task);

        Assert.Multiple(() =>
        {
            Assert.That(repository.DeleteTask(task.Id), Is.True);
            Assert.That(repository.GetAllTasks(), Is.Empty);
        });
    }

    [Test]
    public void DeleteTask_Missing_ReturnsFalse()
    {
        var repository = new InMemoryTaskRepository();
        Assert.That(repository.DeleteTask(999), Is.False);
    }

    [Test]
    public void ToggleTask_FlipsStateAndReturnsSameTask()
    {
        var repository = new InMemoryTaskRepository();
        var task = new SimpleTaskItem("A", 1, null);
        repository.AddTask(task);

        var updated = repository.ToggleTask(task.Id);

        Assert.Multiple(() =>
        {
            Assert.That(updated, Is.SameAs(task));
            Assert.That(updated!.IsDone, Is.True);
        });
    }

    [Test]
    public void ToggleTask_Missing_ReturnsNull()
    {
        var repository = new InMemoryTaskRepository();
        Assert.That(repository.ToggleTask(999), Is.Null);
    }

    [Test]
    public void GetAllTasks_ReturnsCopyOfList()
    {
        var repository = new InMemoryTaskRepository();
        repository.AddTask(new SimpleTaskItem("A", 1, null));

        var list = repository.GetAllTasks();
        list.Clear();

        Assert.That(repository.GetAllTasks(), Has.Count.EqualTo(1));
    }

    [Test]
    public void Proxy_ForwardsToggleAndReturnsUpdatedTask()
    {
        var inner = new InMemoryTaskRepository();
        var proxy = new ProtectedTaskRepositoryProxy(inner);
        var task = new SimpleTaskItem("A", 1, null);
        inner.AddTask(task);

        var updated = proxy.ToggleTask(task.Id);

        Assert.Multiple(() =>
        {
            Assert.That(updated, Is.Not.Null);
            Assert.That(updated!.IsDone, Is.True);
        });
    }

    [Test]
    public void Proxy_AllowsAddInUserMode()
    {
        var proxy = new ProtectedTaskRepositoryProxy(new InMemoryTaskRepository());
        bool original = AppConfig.Instance.IsAdminMode;

        try
        {
            AppConfig.Instance.IsAdminMode = false;
            proxy.AddTask(new SimpleTaskItem("A", 1, null));
            Assert.That(proxy.GetAllTasks(), Has.Count.EqualTo(1));
        }
        finally
        {
            AppConfig.Instance.IsAdminMode = original;
        }
    }

    [Test]
    public void AuditSystem_LogAddsTimestampedRecord()
    {
        var audit = new AuditSystem();
        audit.Log("hello");

        Assert.That(audit.GetRecords().Single(),
            Does.Match(@"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2} \| hello$"));
    }

    [Test]
    public void AuditSystem_GetRecordsReturnsCopy()
    {
        var audit = new AuditSystem();
        audit.Log("hello");

        audit.GetRecords().Clear();

        Assert.That(audit.GetRecords(), Has.Count.EqualTo(1));
    }

    [Test]
    public void AppConfig_Instance_IsAlwaysSameObject()
    {
        var first = AppConfig.Instance;
        var second = AppConfig.Instance;

        Assert.That(second, Is.SameAs(first));
}
}