using System;
using TaskManager_new.Models;

namespace TaskManager_new.Services;

// Singleton: общая конфигурация приложения
public sealed class AppConfig
{
    private static readonly AppConfig _instance = new AppConfig();

    public static AppConfig Instance
    {
        get { return _instance; }
    }

    public bool IsAdminMode { get; set; }

    private AppConfig()
    {
        IsAdminMode = false;
    }
}

// Factory Method: базовый создатель задач
public abstract class TaskCreator
{
    public abstract TaskItem CreateTask(
        string name,
        int priority,
        DateTime? deadline,
        string category,
        string note);

    protected T InitializeTask<T>(
        T task,
        DateTime? deadline,
        string category,
        string note) where T : TaskItem
    {
        task.SetDeadline(deadline);
        task.AttachMetadata(new TaskMetadata(category, note));

        return task;
    }
}

public class SimpleTaskCreator : TaskCreator
{
    public override TaskItem CreateTask(
        string name,
        int priority,
        DateTime? deadline,
        string category,
        string note)
    {
        var task = new SimpleTaskItem(name, priority);

        return InitializeTask(task, deadline, category, note);
    }
}

public class UrgentTaskCreator : TaskCreator
{
    public override TaskItem CreateTask(
        string name,
        int priority,
        DateTime? deadline,
        string category,
        string note)
    {
        // Для срочной задачи сохраняем минимальный приоритет 4.
        var task = new UrgentTaskItem(name, priority);

        // Если срок не задан, срочная задача получает срок через 24 часа.
        DateTime? actualDeadline = deadline ?? DateTime.Now.AddHours(24);

        return InitializeTask(task, actualDeadline, category, note);
    }
}

public class RecurringTaskCreator : TaskCreator
{
    public override TaskItem CreateTask(
        string name,
        int priority,
        DateTime? deadline,
        string category,
        string note)
    {
        var task = new RecurringTaskItem(name, priority, 1);

        return InitializeTask(task, deadline, category, note);
    }
}

// Builder: пошаговое создание подробно настроенной задачи
public interface ITaskBuilder
{
    void Reset();
    void SetName(string name);
    void SetPriority(int priority);
    void SetDeadline(DateTime? deadline);
    void SetMetadata(string category, string note);
    void SetRepeatInterval(int days);
    TaskItem GetResult();
}

public class DetailedTaskBuilder : ITaskBuilder
{
    private TaskItem _task;
    private string _name;
    private int _priority;
    private DateTime? _deadline;
    private string _category;
    private string _note;
    private int _repeatInterval = 1;

    public DetailedTaskBuilder()
    {
        Reset();
    }

    public void Reset()
    {
        _task = null;
        _name = string.Empty;
        _priority = 1;
        _deadline = null;
        _category = "Общее";
        _note = string.Empty;
        _repeatInterval = 1;
    }

    public void SetName(string name)
    {
        _name = name;
    }

    public void SetPriority(int priority)
    {
        _priority = priority;
    }

    public void SetDeadline(DateTime? deadline)
    {
        _deadline = deadline;
    }

    public void SetMetadata(string category, string note)
    {
        _category = category;
        _note = note;
    }

    public void SetRepeatInterval(int days)
    {
        _repeatInterval = days < 1 ? 1 : days;
    }

    public TaskItem GetResult()
    {
        if (_task == null)
        {
            _task = new SimpleTaskItem(_name, _priority);
            _task.SetDeadline(_deadline);
            _task.AttachMetadata(
                new TaskMetadata(_category, _note));
        }

        return _task;
    }

    public void BuildSimpleTask()
    {
        _task = new SimpleTaskItem(_name, _priority);
        FinishBuild();
    }

    public void BuildUrgentTask()
    {
        _task = new UrgentTaskItem(_name, _priority);
        FinishBuild();

        if (_deadline == null)
        {
            _task.SetDeadline(DateTime.Now.AddHours(24));
        }
    }

    public void BuildRecurringTask()
    {
        _task = new RecurringTaskItem(
            _name,
            _priority,
            _repeatInterval);

        FinishBuild();
    }

    private void FinishBuild()
    {
        _task.SetDeadline(_deadline);
        _task.AttachMetadata(
            new TaskMetadata(_category, _note));
    }
}

// Director: задаёт последовательность настройки задачи
public class TaskDirector
{
    public TaskItem ConstructTask(
        ITaskBuilder builder,
        string name,
        int priority,
        DateTime? deadline,
        string category,
        string note,
        string taskType,
        int repeatInterval)
    {
        builder.Reset();
        builder.SetName(name);
        builder.SetPriority(priority);
        builder.SetDeadline(deadline);
        builder.SetMetadata(category, note);
        builder.SetRepeatInterval(repeatInterval);

        DetailedTaskBuilder detailedBuilder =
            builder as DetailedTaskBuilder;

        if (detailedBuilder == null)
        {
            return builder.GetResult();
        }

        switch (taskType)
        {
            case "Срочная":
                detailedBuilder.BuildUrgentTask();
                break;

            case "Повторяющаяся":
                detailedBuilder.BuildRecurringTask();
                break;

            default:
                detailedBuilder.BuildSimpleTask();
                break;
        }

        TaskItem result = builder.GetResult();

        return result;
    }
}