using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TaskManager_new.Models;

namespace TaskManager_new;

// ============================
// Bridge: способ вывода отчёта
// ============================

public interface IReportDevice
{
    void Display(string report);
}

// Вывод через MessageBox
public class MessageBoxReportDevice : IReportDevice
{
    public void Display(string report)
    {
        MessageBox.Show(
            report,
            "Отчёт по задачам",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}

// Вывод в список журнала формы
public class LogListReportDevice : IReportDevice
{
    private readonly ListBox _logList;

    public LogListReportDevice(ListBox logList)
    {
        if (logList == null)
        {
            throw new ArgumentNullException("logList");
        }

        _logList = logList;
    }

    public void Display(string report)
    {
        _logList.Items.Add("===== ОТЧЁТ =====");

        string[] lines = report.Split(
            new[] { Environment.NewLine },
            StringSplitOptions.None);

        foreach (string line in lines)
        {
            _logList.Items.Add(line);
        }

        _logList.Items.Add("=================");
    }
}

// ============================
// Bridge: базовый отчёт
// ============================

public abstract class TaskReport
{
    protected readonly IReportDevice Device;

    protected TaskReport(IReportDevice device)
    {
        if (device == null)
        {
            throw new ArgumentNullException("device");
        }

        Device = device;
    }

    public abstract string GenerateReport(
        IEnumerable<TaskItem> tasks);

    public void ShowReport(IEnumerable<TaskItem> tasks)
    {
        string report = GenerateReport(tasks);
        Device.Display(report);
    }
}

// ============================
// Краткий отчёт
// ============================

public class ShortTaskReport : TaskReport
{
    public ShortTaskReport(IReportDevice device)
        : base(device)
    {
    }

    public override string GenerateReport(
        IEnumerable<TaskItem> tasks)
    {
        if (tasks == null)
        {
            throw new ArgumentNullException("tasks");
        }

        List<TaskItem> taskList = tasks.ToList();

        int total = taskList.Count;
        int completed = taskList.Count(task => task.IsDone);
        int pending = total - completed;

        StringBuilder report = new StringBuilder();

        report.AppendLine("КРАТКИЙ ОТЧЁТ");
        report.AppendLine("--------------------");
        report.AppendLine("Всего задач: " + total);
        report.AppendLine("Выполнено: " + completed);
        report.AppendLine("Не выполнено: " + pending);

        if (total > 0)
        {
            double percentage =
                (double)completed / total * 100;

            report.AppendLine(
                "Выполнено: " + percentage.ToString("F1") + "%");
        }

        return report.ToString();
    }
}

// ============================
// Подробный отчёт
// ============================

public class DetailedTaskReport : TaskReport
{
    public DetailedTaskReport(IReportDevice device)
        : base(device)
    {
    }

    public override string GenerateReport(
        IEnumerable<TaskItem> tasks)
    {
        if (tasks == null)
        {
            throw new ArgumentNullException("tasks");
        }

        List<TaskItem> taskList = tasks.ToList();

        StringBuilder report = new StringBuilder();

        report.AppendLine("ПОДРОБНЫЙ ОТЧЁТ");
        report.AppendLine("====================");
        report.AppendLine("Всего задач: " + taskList.Count);
        report.AppendLine();

        foreach (TaskItem task in taskList)
        {
            report.AppendLine("Задача: " + task.Name);
            report.AppendLine("ID: " + task.Id);
            report.AppendLine(
                "Статус: " +
                (task.IsDone ? "Выполнена" : "Не выполнена"));
            report.AppendLine("Приоритет: " + task.Priority);

            report.AppendLine(
                "Дата создания: " +
                task.CreatedAt.ToString("dd.MM.yyyy HH:mm"));

            report.AppendLine(
                "Срок: " +
                (task.Deadline.HasValue
                    ? task.Deadline.Value.ToString("dd.MM.yyyy HH:mm")
                    : "Не установлен"));

            if (task.Metadata != null)
            {
                report.AppendLine(
                    "Категория: " + task.Metadata.Category);

                report.AppendLine(
                    "Заметка: " + task.Metadata.Note);
            }

            report.AppendLine(
                "Тип: " + task.GetTaskBadge());

            report.AppendLine("--------------------");
        }

        return report.ToString();
    }
}