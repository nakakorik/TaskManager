using System;
using System.Collections.Generic;
using System.Globalization;

using TaskManager_new.Models;
using TaskManager_new.Services;

namespace TaskManager_new.Repositories;

// ============================
// Repository: интерфейсы
// ============================

public interface ITaskReader
{
    TaskItem? GetById(int taskId);
    List<TaskItem> GetAllTasks();

    ITaskIterator<TaskItem> CreateIterator();
}

public interface ITaskWriter
{
    void AddTask(TaskItem task);

    bool DeleteTask(int taskId);

    TaskItem? ToggleTask(int taskId);
}

public interface ITaskRepository : ITaskReader, ITaskWriter
{
}

// ============================
// Repository: хранение задач
// ============================

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks =
        new List<TaskItem>();

    private int _nextId = 1;

    public TaskItem? GetById(int taskId)
    {
        return _tasks.Find(item => item.Id == taskId);
    }

    public void AddTask(TaskItem task)
    {
        if (task == null)
            throw new ArgumentNullException(nameof(task));

        if (task.Id == 0)
            task.AssignId(_nextId++);

        _tasks.Add(task);
    }

    public bool DeleteTask(int taskId)
    {
        TaskItem? task = _tasks.Find(item => item.Id == taskId);
        if (task == null)
        {
            return false;
        }

        _tasks.Remove(task);
        return true;
    }

    public TaskItem? ToggleTask(int taskId)
    {
        TaskItem? task = _tasks.Find(item => item.Id == taskId);

        if (task == null)
        {
            return null;
        }

        task.ChangeIsDone(!task.IsDone);
        return task;
    }

    public List<TaskItem> GetAllTasks()
    {
        return new List<TaskItem>(_tasks);
    }

    public ITaskIterator<TaskItem> CreateIterator()
    {
        return new TaskListIterator(GetAllTasks());
    }
}

// ============================
// Proxy: защита репозитория
// ============================

public class ProtectedTaskRepositoryProxy : ITaskRepository
{
    private readonly ITaskRepository _repository;

    public TaskItem? GetById(int taskId)
    {
        return _repository.GetById(taskId);
    }

    public ProtectedTaskRepositoryProxy(
        ITaskRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);

        _repository = repository;
    }

    public void AddTask(TaskItem task)
    {
        _repository.AddTask(task);
    }

    public bool DeleteTask(int taskId)
    {
        if (!AppConfig.Instance.IsAdminMode)
        {
            return false;
        }

        return _repository.DeleteTask(taskId);
    }

    public TaskItem? ToggleTask(int taskId)
    {
        return _repository.ToggleTask(taskId);
    }

    public List<TaskItem> GetAllTasks()
    {
        return _repository.GetAllTasks();
    }

    public ITaskIterator<TaskItem> CreateIterator()
    {
        return _repository.CreateIterator();
    }
}

// ============================
// логирование
// ============================

public interface ILogger
{
    void Log(string message);
}

// система аудита.

public class AuditSystem : ILogger
{
    private readonly List<string> _records =
        new List<string>();

    public void Log(string message)
    {
        string record =
            $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)} | {message}";

        _records.Add(record);
    }

    public List<string> GetRecords()
    {
        return new List<string>(_records);
    }
}