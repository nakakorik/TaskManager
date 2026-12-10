namespace TaskManager_new.Models;
//не используются 
public class TaskMetadata
{
    public string Category { get; private set; }

    public string Note { get; private set; }

    // Конструктор для EF Core
    private TaskMetadata()
    {
        Category = "Общее";
        Note = string.Empty;
    }

    public TaskMetadata(string category, string note)
    {
        Category = string.IsNullOrWhiteSpace(category)
            ? "Общее"
            : category;

        Note = note ?? string.Empty;
    }
}