using Microsoft.EntityFrameworkCore;

using TaskManager_new.Data;
using TaskManager_new.Models;
using TaskManager_new.Services;

namespace TaskManager_new.Repositories;

public class EfTaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskItem? GetById(int taskId)
    {
        return _context.Tasks.Find(taskId);
    }

    public EfTaskRepository(AppDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _context = context;
    }

    public void AddTask(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);

        _context.Tasks.Add(task);
        _context.SaveChanges();
    }

    public TaskItem? ToggleTask(int taskId)
    {
        TaskItem? task = _context.Tasks.Find(taskId);

        if (task == null)
        {
            return null;
        }

        task.ChangeIsDone(!task.IsDone);
        _context.SaveChanges();

        return task; // отдаём то же состояние, что записано в БД
    }

    public bool DeleteTask(int taskId)
    {
        TaskItem? task = _context.Tasks.Find(taskId);
        if (task == null)
            return false;

        _context.Tasks.Remove(task);
        _context.SaveChanges();

        return true;
    }

    public List<TaskItem> GetAllTasks()
    {
        return _context.Tasks
            .AsNoTracking()
            .ToList();
    }

    public ITaskIterator<TaskItem> CreateIterator()
    {
        return new TaskListIterator(GetAllTasks());
    }
}