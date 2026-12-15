using System;
using System.Collections.Generic;
using System.Linq;
using TaskManager_new.Models;

namespace TaskManager_new.Services;

public class TaskStatisticsCalculator
{
    public int TotalCount { get; private set; }
    public int CompletedCount { get; private set; }
    public int PendingCount { get; private set; }
    public int HighPriorityCount { get; private set; }
    public int OverdueCount { get; private set; }

    public double CompletionPercentage
    {
        get
        {
            if (TotalCount == 0)
            {
                return 0;
            }

            return (double)CompletedCount / TotalCount * 100;
        }
    }

    public void Calculate(IEnumerable<TaskItem> tasks)
    {
        ArgumentNullException.ThrowIfNull(tasks);

        List<TaskItem> taskList = tasks.ToList();

        TotalCount = taskList.Count;

        CompletedCount = taskList.Count(task => task.IsDone);

        PendingCount = taskList.Count(task => !task.IsDone);

        HighPriorityCount = taskList.Count(task => task.Priority >= 4);

        OverdueCount = taskList.Count(task => task.IsOverdue);
    }

    public string GetSummary()
    {
        return
            $"Всего задач: {TotalCount}{Environment.NewLine}" +
            $"Выполнено: {CompletedCount}{Environment.NewLine}" +
            $"Осталось: {PendingCount}{Environment.NewLine}" +
            $"Высокий приоритет: {HighPriorityCount}{Environment.NewLine}" +
            $"Просрочено: {OverdueCount}{Environment.NewLine}" +
            $"Процент выполнения: {CompletionPercentage:F1}%";
    }
}