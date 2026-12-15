using TaskManager_new.Forms;

namespace TaskManager_new.Models;

public abstract class TaskItem
{
    public static int TotalCreatedCount { get; private set; }

    private string _name = string.Empty;
    private int _priority;
    private bool _isDone;

    public bool IsUrgent { get; set; }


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



    public bool IsOverdue =>
        !IsDone &&
        Deadline.HasValue &&
        Deadline.Value < DateTime.Now;

    
    protected TaskItem()
    {
        _name = string.Empty;

    }
    
    protected TaskItem(string name, int priority, DateTime? deadline)
    {
        Name = name;
        Priority = priority;
        Deadline = deadline;
        IsDone = false;
        CreatedAt = DateTime.Now;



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



    public void ChangeIsDone(bool isDone)
    {
        IsDone = isDone;

    }

    public abstract string GetTaskBadge();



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


    public SimpleTaskItem(string name, int priority, DateTime? deadline) 
    :base(name, priority, deadline)
    { }
    public override string GetTaskBadge()
    {
        if (IsUrgent)
        {
            return "[СРОЧНО]";
        }
        else
        {
            return "[Обычная]";
        }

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
        int priority, DateTime? deadline,
        int repeatInterval)
        : base(name, priority, deadline)
    {
        RepeatInterval = repeatInterval < 1 ? 1 : repeatInterval;
    }

    public override string GetTaskBadge()
    {
        return "[Повтор]";
    }


}

