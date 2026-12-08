using TaskManager_new.Forms;

namespace TaskManager_new.Models;

public abstract class TaskItem
{
    public static int TotalCreatedCount { get; private set; }

    private string _name = string.Empty;
    private int _priority;
    private bool _isDone;

    public static ITaskStatusStyle CurrentStatusStyle { get; set; }
        = new LightStatusStyle();

    public int Id { get; private set; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Название задачи не может быть пустым.");

            _name = value.Trim();
        }
    }

    public int Priority
    {
        get => _priority;
        set => _priority = Math.Clamp(value, 1, 5);
    }

    public bool IsDone
    {
        get => _isDone;
        protected set => _isDone = value;
    }

    public DateTime CreatedAt { get; private set; }

    // Новый срок выполнения для любой задачи
    public DateTime? Deadline { get; private set; }

    public TaskMetadata Metadata { get; private set; }

    public bool IsOverdue =>
        !IsDone &&
        Deadline.HasValue &&
        Deadline.Value < DateTime.Now;

    
    protected TaskItem()
    {
        _name = string.Empty;
        Metadata = new TaskMetadata("Общее", string.Empty);
    }
    
    protected TaskItem(string name, int priority)
    {
        Name = name;
        Priority = priority;

        IsDone = false;
        CreatedAt = DateTime.Now;

        Metadata = new TaskMetadata("Общее", string.Empty);

        TotalCreatedCount++;
    }

    public static string GetCreatedSummary()
    {
        return $"Создано за сессию: {TotalCreatedCount}";
    }

    public void AssignId(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        Id = id;
    }

    public void SetDeadline(DateTime? deadline)
    {
        Deadline = deadline;
    }

    public void AttachMetadata(TaskMetadata metadata)
    {
        Metadata = metadata ??
                   throw new ArgumentNullException(nameof(metadata));
    }

    public void ChangeIsDone(bool isDone)
    {
        IsDone = isDone;
    }

    public abstract string GetTaskBadge();

    public virtual string GetDisplayDetails()
    {
        return $"({Metadata.Category})";
    }

    public override string ToString()
    {
        string status = CurrentStatusStyle.FormatStatus(IsDone);

        string deadlineText = Deadline.HasValue
            ? Deadline.Value.ToString("dd.MM.yyyy")
            : "не указан";

        string overdueText = IsOverdue ? " [ПРОСРОЧЕНО]" : "";
        
        return $"{status} | {Name} | Приоритет: {Priority} | Дата создания: {CreatedAt} | Срок: {deadlineText}{overdueText}";
    }
}

public class SimpleTaskItem : TaskItem
{
    private SimpleTaskItem() : base()
    {
    }
    
    public SimpleTaskItem(string name, int priority)
        : base(name, priority)
    {
    }

    public override string GetTaskBadge()
    {
        return "[Обычная]";
    }
}

public class UrgentTaskItem : TaskItem
{
    private UrgentTaskItem() : base()
    {
    }
    
    public UrgentTaskItem(string name, int priority)
        : base(name, Math.Max(priority, 4))
    {
    }

    public override string GetTaskBadge()
    {
        return "[СРОЧНО]";
    }
}

public class RecurringTaskItem : TaskItem
{
    private RecurringTaskItem() : base()
    {
        RepeatInterval = 1;
    }
    
    public int RepeatInterval { get; private set; }

    public RecurringTaskItem(
        string name,
        int priority,
        int repeatInterval)
        : base(name, priority)
    {
        RepeatInterval = repeatInterval < 1 ? 1 : repeatInterval;
    }

    public override string GetTaskBadge()
    {
        return "[Повтор]";
    }

    public override string GetDisplayDetails()
    {
        return $"({Metadata.Category}, {RepeatInterval})";
    }
}

public class TaskEventArgs : EventArgs
{
    public TaskItem Task { get; }

    public string Action { get; }

    public TaskEventArgs(TaskItem task, string action)
    {
        Task = task;
        Action = action;
    }
}