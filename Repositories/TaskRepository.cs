using System;
using System.Collections.Generic;
using TaskManager_new.Models;
using TaskManager_new.Services;
using static Microsoft.Data.SqlClient.Internal.SqlClientEventSource;

namespace TaskManager_new.Repositories;

// ============================
// Repository: интерфейсы
// ============================

public interface ITaskReader
{
    List<TaskItem> GetAllTasks();

    ITaskIterator<TaskItem> CreateIterator();
}

public interface ITaskWriter
{
    void AddTask(TaskItem task);

    bool DeleteTask(int taskId);

    void ToggleTask(int taskId);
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
        TaskItem task = _tasks.Find(item => item.Id == taskId);

        if (task == null)
        {
            return false;
        }

        _tasks.Remove(task);
        return true;
    }

    public void ToggleTask(int taskId)
    {
        TaskItem task = _tasks.Find(item => item.Id == taskId);

        if (task == null)
        {
            return;
        }
        task.ChangeIsDone(!task.IsDone);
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

    public ProtectedTaskRepositoryProxy(
        ITaskRepository repository)
    {
        if (repository == null)
        {
            throw new ArgumentNullException("repository");
        }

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
    public void ToggleTask(int taskId)
    {
        _repository.ToggleTask(taskId);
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
// Adapter: логирование
// ============================

public interface ILogger
{
    void Log(string message);
}

// Условная старая система аудита.
// Сохраняет записи в собственной коллекции.
public class LegacyAuditSystem
{
    private readonly List<string> _records =
        new List<string>();

    public void WriteAudit(string message)
    {
        string record =
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            + " | "
            + message;

        _records.Add(record);
    }

    public List<string> GetRecords()
    {
        return new List<string>(_records);
    }
}

public class AuditLoggerAdapter : ILogger
{
    private readonly LegacyAuditSystem _legacySystem;

    public AuditLoggerAdapter(
        LegacyAuditSystem legacySystem)
    {
        if (legacySystem == null)
        {
            throw new ArgumentNullException("legacySystem");
        }

        _legacySystem = legacySystem;
    }

    public void Log(string message)
    {
        _legacySystem.WriteAudit(message);
    }
}