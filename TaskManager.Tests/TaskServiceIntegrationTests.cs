using TaskManager_new.Models;
using TaskManager_new.Repositories;
using TaskManager_new.Services;

namespace TaskManager.Tests;

[TestFixture]
[Category("Integration")]
public class TaskServiceIntegrationTests
{
    [Test]
    public void AddTask_PersistsTaskLogsAndRaisesChangeEvent()
    {
        var repository = new InMemoryTaskRepository();
        var logger = new AuditSystem();
        var service = new TaskService(repository, logger);
        TaskChangedEventArgs? change = null;
        service.TaskChanged += (_, args) => change = args;
        var task = new SimpleTaskItem("Write tests", 3, null);

        service.AddTask(task);

        Assert.Multiple(() =>
        {
            Assert.That(service.GetAllTasks(), Has.Count.EqualTo(1));
            Assert.That(service.GetAllTasks()[0].Name, Is.EqualTo("Write tests"));
            Assert.That(change, Is.Not.Null);
            Assert.That(change!.Task, Is.SameAs(task));
            Assert.That(change.Action, Is.EqualTo("Добавлена"));
            Assert.That(logger.GetRecords(), Has.Count.EqualTo(1));
            Assert.That(logger.GetRecords()[0], Does.Contain("Добавлена задача: Write tests"));
        });
    }

    [Test]
    public void ToggleDone_UpdatesStateAndRaisesCorrectActionForBothTransitions()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository, new AuditSystem());
        var actions = new List<string>();
        service.TaskChanged += (_, args) => actions.Add(args.Action);
        var task = new SimpleTaskItem("Write tests", 3, null);
        service.AddTask(task);
        actions.Clear();

        bool firstToggle = service.ToggleDone(task.Id);
        bool doneAfterFirstToggle = service.GetAllTasks()[0].IsDone;
        bool secondToggle = service.ToggleDone(task.Id);

        Assert.Multiple(() =>
        {
            Assert.That(firstToggle, Is.True);
            Assert.That(doneAfterFirstToggle, Is.True);
            Assert.That(secondToggle, Is.True);
            Assert.That(service.GetAllTasks()[0].IsDone, Is.False);
            Assert.That(actions, Is.EqualTo(new[] { "Выполнена", "Возвращена в работу" }));
        });
    }

    [Test]
    public void DeleteTask_DeletesExistingTaskAndReturnsFalseForMissingTask()
    {
        var repository = new InMemoryTaskRepository();
        var service = new TaskService(repository, new AuditSystem());
        var actions = new List<string>();
        service.TaskChanged += (_, args) => actions.Add(args.Action);
        var task = new SimpleTaskItem("Remove me", 2, null);
        service.AddTask(task);
        actions.Clear();

        bool deleted = service.DeleteTask(task.Id);
        bool missingDeleted = service.DeleteTask(task.Id);

        Assert.Multiple(() =>
        {
            Assert.That(deleted, Is.True);
            Assert.That(missingDeleted, Is.False);
            Assert.That(service.GetAllTasks(), Is.Empty);
            Assert.That(actions, Is.EqualTo(new[] { "Удалена" }));
        });
    }

    [Test]
    public void ProtectedRepositoryProxy_RequiresAdminModeToDelete()
    {
        var innerRepository = new InMemoryTaskRepository();
        var proxy = new ProtectedTaskRepositoryProxy(innerRepository);
        var task = new SimpleTaskItem("Protected", 2, null);
        innerRepository.AddTask(task);
        bool originalAdminMode = AppConfig.Instance.IsAdminMode;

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
                Assert.That(innerRepository.GetAllTasks(), Is.Empty);
            });
        }
        finally
        {
            AppConfig.Instance.IsAdminMode = originalAdminMode;
        }
    }

    [Test]
    public void RepositoryIterator_VisitsTasksInInsertionOrder()
    {
        var repository = new InMemoryTaskRepository();
        repository.AddTask(new SimpleTaskItem("First", 1, null));
        repository.AddTask(new SimpleTaskItem("Second", 2, null));
        var iterator = repository.CreateIterator();

        Assert.That(iterator.HasNext(), Is.True);
        Assert.That(iterator.Next().Name, Is.EqualTo("First"));
        Assert.That(iterator.HasNext(), Is.True);
        Assert.That(iterator.Next().Name, Is.EqualTo("Second"));
        Assert.That(iterator.HasNext(), Is.False);
        Assert.Throws<InvalidOperationException>(() => iterator.Next());
    }
}
