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
    public event EventHandler<TaskChangedEventArgs> TaskChanged;

    public void Notify(TaskItem task, string action)
    {
        EventHandler<TaskChangedEventArgs> handler = TaskChanged;

        if (handler != null)
        {
            handler(
                this,
                new TaskChangedEventArgs(task, action));
        }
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
    public event EventHandler<TaskChangedEventArgs> TaskChanged;

    public TaskService(
        ITaskRepository repository,
        ILogger logger)
    {
        if (repository == null)
        {
            throw new ArgumentNullException("repository");
        }

        _repository = repository;
        _logger = logger;
        _notifier = new TaskEventNotifier();

        _notifier.TaskChanged += OnTaskChanged;

    }

    public void AddTask(TaskItem task)
    {

        _repository.AddTask(task);
       
        
         Log("Добавлена задача: " + task.Name);
         _notifier.Notify(task, "Добавлена");
        

    }

    public bool ToggleDone(int taskId)
    {
        TaskItem task = FindTask(taskId);

        if (task == null)
        {
            return false;
        }


        _repository.ToggleTask(taskId);

       string action = !task.IsDone
                ? "Выполнена"
                : "Возвращена в работу";

       Log(action + ": " + task.Name);
       _notifier.Notify(task, action);
        

        return true;
    }

    public bool DeleteTask(int taskId)
    {
        TaskItem task = FindTask(taskId);

        if (task == null)
        {
            return false;
        }

        bool success = _repository.DeleteTask(taskId);


        if (success)
        {
            Log("Удалена задача: " + task.Name);
            _notifier.Notify(task, "Удалена");
        }

        
        return success;
    }

    public System.Collections.Generic.List<TaskItem> GetAllTasks()
    {
        return _repository.GetAllTasks();
    }

    private TaskItem FindTask(int taskId)
    {
        foreach (TaskItem task in _repository.GetAllTasks())
        {
            if (task.Id == taskId)
            {
                return task;
            }
        }

        return null;
    }

    private void Log(string message)
    {
        if (_logger != null)
        {
            _logger.Log(message);
        }
    }

    private void OnTaskChanged(
        object sender,
        TaskChangedEventArgs e)
    {
        EventHandler<TaskChangedEventArgs> handler =
            TaskChanged;

        if (handler != null)
        {
            handler(this, e);
        }
    }
}