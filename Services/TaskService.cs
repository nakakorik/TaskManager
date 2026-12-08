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
// Chain of Responsibility
// ============================

public enum TaskRequestType
{
    Add,
    ToggleDone,
    Delete
}

public class TaskRequest
{
    public TaskRequestType Type { get; private set; }
    public TaskItem Task { get; private set; }
    public int TaskId { get; private set; }

    public TaskRequest(TaskItem task)
    {
        Type = TaskRequestType.Add;
        Task = task;
    }

    public TaskRequest(TaskRequestType type, int taskId)
    {
        Type = type;
        TaskId = taskId;
    }
}

public interface ITaskRequestHandler
{
    bool Handle(TaskRequest request);
}

public abstract class BaseTaskRequestHandler
    : ITaskRequestHandler
{
    private ITaskRequestHandler _nextHandler;

    public void SetNext(ITaskRequestHandler nextHandler)
    {
        _nextHandler = nextHandler;
    }

    public virtual bool Handle(TaskRequest request)
    {
        if (_nextHandler != null)
        {
            return _nextHandler.Handle(request);
        }

        return false;
    }
}

// Обработчик добавления
public class AddTaskRequestHandler
    : BaseTaskRequestHandler
{
    private readonly ITaskRepository _repository;

    public AddTaskRequestHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public override bool Handle(TaskRequest request)
    {
        if (request.Type != TaskRequestType.Add)
        {
            return base.Handle(request);
        }

        if (request.Task == null)
        {
            return false;
        }

        _repository.AddTask(request.Task);
        return true;
    }
}

// Обработчик переключения статуса
public class ToggleDoneRequestHandler
    : BaseTaskRequestHandler
{
    private readonly ITaskRepository _repository;

    public ToggleDoneRequestHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public override bool Handle(TaskRequest request)
    {
        if (request.Type != TaskRequestType.ToggleDone)
        {
            return base.Handle(request);
        }

        TaskItem task = FindTask(request.TaskId);

        if (task == null)
        {
            return false;
        }


        _repository.ToggleTask(request.TaskId);
        return true;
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
}

// Обработчик удаления
public class DeleteTaskRequestHandler
    : BaseTaskRequestHandler
{
    private readonly ITaskRepository _repository;

    public DeleteTaskRequestHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public override bool Handle(TaskRequest request)
    {
        if (request.Type != TaskRequestType.Delete)
        {
            return base.Handle(request);
        }

        return _repository.DeleteTask(request.TaskId);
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

    private readonly ITaskRequestHandler _requestChain;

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

        // Собираем цепочку обработчиков.
        AddTaskRequestHandler addHandler =
            new AddTaskRequestHandler(_repository);

        ToggleDoneRequestHandler toggleHandler =
            new ToggleDoneRequestHandler(_repository);

        DeleteTaskRequestHandler deleteHandler =
            new DeleteTaskRequestHandler(_repository);

        addHandler.SetNext(toggleHandler);
        toggleHandler.SetNext(deleteHandler);

        _requestChain = addHandler;
    }

    public void AddTask(TaskItem task)
    {
        bool success = _requestChain.Handle(
            new TaskRequest(task));

        if (success)
        {
            Log("Добавлена задача: " + task.Name);
            _notifier.Notify(task, "Добавлена");
        }
    }

    public bool ToggleDone(int taskId)
    {
        TaskItem task = FindTask(taskId);

        if (task == null)
        {
            return false;
        }

        bool success = _requestChain.Handle(
            new TaskRequest(
                TaskRequestType.ToggleDone,
                taskId));

        if (success)
        {
            string action = task.IsDone
                ? "Выполнена"
                : "Возвращена в работу";

            Log(action + ": " + task.Name);
            _notifier.Notify(task, action);
        }

        return success;
    }

    public bool DeleteTask(int taskId)
    {
        TaskItem task = FindTask(taskId);

        if (task == null)
        {
            return false;
        }

        bool success = _requestChain.Handle(
            new TaskRequest(
                TaskRequestType.Delete,
                taskId));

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