using System;
using TaskManager_new.Models;
using TaskManager_new.Repositories;

namespace TaskManager_new.Services;

// ============================
// Observer: уведомления
// ============================

public class TaskChangedEventArgs : EventArgs
{
    public TaskItem Task { get; private set; }
    public string Action { get; private set; }

    public TaskChangedEventArgs(TaskItem task, string action)
    {
        Task = task;
        Action = action;
    }
}

public class TaskEventNotifier
{
    public event EventHandler<TaskChangedEventArgs>? TaskChanged;

    public void Notify(TaskItem task, string action)
    {
        TaskChanged?.Invoke(this, new TaskChangedEventArgs(task, action));
    }
}

// ============================
// Основной сервис задач
// ============================

public class TaskService
{
    private readonly ITaskRepository _repository;
    private readonly ILogger _logger;
    private readonly TaskEventNotifier _notifier;
    public event EventHandler<TaskChangedEventArgs>? TaskChanged;

    public TaskService(
        ITaskRepository repository,
        ILogger logger)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(logger);

        _repository = repository;
        _logger = logger;
        _notifier = new TaskEventNotifier();

        _notifier.TaskChanged += OnTaskChanged;
    }

    public void AddTask(TaskItem task)
    {
        _repository.AddTask(task);

        Log($"Добавлена задача: {task.Name}");
        _notifier.Notify(task, "Добавлена");
    }

    public bool ToggleDone(int taskId)
    {
        TaskItem? updated = _repository.ToggleTask(taskId);

        if (updated == null)
        {
            return false;
        }

        string action = updated.IsDone
            ? "Выполнена"
            : "Возвращена в работу";

        Log($"{action}: {updated.Name}");
        _notifier.Notify(updated, action);

        return true;
    }

    public bool DeleteTask(int taskId)
    {
        TaskItem? task = _repository.GetById(taskId);

        if (task == null)
        {
            return false;
        }

        bool success = _repository.DeleteTask(taskId);


        if (success)
        {
            Log($"Удалена задача: {task.Name}");
            _notifier.Notify(task, "Удалена");
        }

        
        return success;
    }

    public List<TaskItem> GetAllTasks()
    {
        return _repository.GetAllTasks();
    }

    private void Log(string message)
    {
        _logger.Log(message);
    }

    private void OnTaskChanged(
        object? sender,
        TaskChangedEventArgs e)
    {
        TaskChanged?.Invoke(this, e);
    }
}