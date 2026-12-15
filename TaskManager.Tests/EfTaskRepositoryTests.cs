using Microsoft.EntityFrameworkCore;
using TaskManager_new.Data;
using TaskManager_new.Models;
using TaskManager_new.Repositories;
using TaskManager_new.Services;

namespace TaskManager.Tests;

[TestFixture]
[Category("Integration")]
public class EfTaskRepositoryTests
{
    private static DbContextOptions<AppDbContext> CreateOptions(string dbName)
    {
        return new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
    }

    [Test]
    public void UrgentTask_KeepsIsUrgentAfterReadingFromDatabase()
    {
        var options = CreateOptions(nameof(UrgentTask_KeepsIsUrgentAfterReadingFromDatabase));

        using (var writeContext = new AppDbContext(options))
        {
            writeContext.Tasks.Add(
                new SimpleTaskItem("Urgent report", 5, null) { IsUrgent = true });
            writeContext.SaveChanges();
        }

        // новый контекст = реальное чтение "из базы", как у чекера
        using var readContext = new AppDbContext(options);
        TaskItem loaded = readContext.Tasks.Single();

        Assert.Multiple(() =>
        {
            Assert.That(loaded.IsUrgent, Is.True);
            Assert.That(loaded.GetTaskBadge(), Is.EqualTo("[СРОЧНО]"));
        });
    }

    [Test]
    public void ToggleDone_EventCarriesActionAndNewState_WithEfRepository()
    {
        var options = CreateOptions(nameof(ToggleDone_EventCarriesActionAndNewState_WithEfRepository));

        int taskId;
        using (var seedContext = new AppDbContext(options))
        {
            var task = new SimpleTaskItem("Write tests", 3, null);
            seedContext.Tasks.Add(task);
            seedContext.SaveChanges();
            taskId = task.Id;
        }

        using var context = new AppDbContext(options);
        var service = new TaskService(new EfTaskRepository(context), new AuditSystem());

        // фиксируем состояние В МОМЕНТ события, а не после
        var observed = new List<(string Action, bool IsDone)>();
        service.TaskChanged += (_, args) => observed.Add((args.Action, args.Task.IsDone));

        Assert.That(service.ToggleDone(taskId), Is.True);
        Assert.That(service.ToggleDone(taskId), Is.True);

        Assert.That(observed, Is.EqualTo(new[]
        {
            ("Выполнена", true),
            ("Возвращена в работу", false)
        }));

        using var checkContext = new AppDbContext(options);
        Assert.That(checkContext.Tasks.Single().IsDone, Is.False);
    }
}