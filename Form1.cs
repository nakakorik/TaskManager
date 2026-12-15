using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using TaskManager_new.Forms;
using TaskManager_new.Models;
using TaskManager_new.Repositories;
using TaskManager_new.Services;
using Microsoft.EntityFrameworkCore;
using TaskManager_new.Data;

namespace TaskManager_new;

public partial class Form1 : Form
{
    private readonly ITaskRepository _repository;
    private readonly ILogger _logger;
    private readonly AppDbContext _dbContext;

    private readonly TaskService _taskService;
    private readonly TaskViewProcessor _viewProcessor;
    private readonly TaskStatisticsCalculator _statsCalculator;




    public Form1()
    {
        InitializeComponent();

        // Database + Repository + Proxy
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(DatabaseSettings.ConnectionString)
            .Options;

        _dbContext = new AppDbContext(options);

        ITaskRepository realRepository =
            new EfTaskRepository(_dbContext);

        _repository =
            new ProtectedTaskRepositoryProxy(realRepository);

        // Logger
        _logger = new AuditSystem();

        // Основной сервис задач
        _taskService = new TaskService(_repository, _logger);

        // Strategy + Iterator
        _viewProcessor = new TaskViewProcessor();

        // Статистика
        _statsCalculator = new TaskStatisticsCalculator();



        // Observer
        _taskService.TaskChanged += TaskService_TaskChanged;

        // Заполнение списков
        InitializeComboBoxes();

        // Начальные настройки
        AppConfig.Instance.IsAdminMode =
            chbx_AdminMode.Checked;

        UpdateStatistics();
        ApplyFilter();
    }

    // ============================
    // Инициализация срока задачи
    // ============================

    private void checkBoxHasDeadline_CheckedChanged(object sender, EventArgs e)
    {
        dateTimePickerDeadline.Enabled =
            checkBoxHasDeadline.Checked;
    }

    // ============================
    // Инициализация списков
    // ============================

    private void InitializeComboBoxes()
    {
        comboBoxFilter.Items.Clear();
        comboBoxTaskType.Items.Clear();
        comboBoxSort.Items.Clear();
        comboBoxTheme.Items.Clear();
        comboBoxReportFormat.Items.Clear();
        comboBoxReportDevice.Items.Clear();

        comboBoxFilter.Items.AddRange(new object[]
        {
            "Все задачи",
            "Выполненные",
            "Невыполненные",
            "Высокий приоритет (>= 4)",
            "Невыполненные с приоритетом >= 3"
        });

        comboBoxTaskType.Items.AddRange(new object[]
        {
            "Обычная",
            "Срочная",
            "Повторяющаяся"
        });

        comboBoxSort.Items.AddRange(new object[]
        {
            "Статус и приоритет",
            "По дате создания",
            "По названию (А–Я)"
        });

        comboBoxTheme.Items.AddRange(new object[]
        {
            "Светлая тема",
            "Тёмная тема"
        });

        comboBoxReportFormat.Items.AddRange(new object[]
        {
            "Краткий отчёт",
            "Подробный отчёт"
        });

        comboBoxReportDevice.Items.AddRange(new object[]
        {
            "В окно (MessageBox)",
            "В лог (LB_Log)"
        });

        comboBoxFilter.SelectedIndex = 0;
        comboBoxTaskType.SelectedIndex = 0;
        comboBoxSort.SelectedIndex = 0;
        comboBoxTheme.SelectedIndex = 0;
        comboBoxReportFormat.SelectedIndex = 0;
        comboBoxReportDevice.SelectedIndex = 0;
    }

    // ============================
    // Фильтрация
    // ============================

    private ITaskFilterStrategy GetSelectedFilterStrategy()
    {
        switch (comboBoxFilter.SelectedIndex)
        {
            case 1:
                return new CompletedTasksFilterStrategy();

            case 2:
                return new PendingTasksFilterStrategy();

            case 3:
                return new HighPriorityFilterStrategy();

            case 4:
                return new ImportantPendingFilterStrategy();

            default:
                return new AllTasksFilterStrategy();
        }
    }

    // ============================
    // Сортировка
    // ============================

    private ITaskSortStrategy GetSelectedSortStrategy()
    {
        switch (comboBoxSort.SelectedIndex)
        {
            case 1:
                return new CreatedDateSortStrategy();

            case 2:
                return new NameSortStrategy();

            default:
                return new StatusPrioritySortStrategy();
        }
    }

    private void ApplyFilter()
    {
        if (_viewProcessor == null ||
            _repository == null)
        {
            return;
        }

        _viewProcessor.SetFilterStrategy(
            GetSelectedFilterStrategy());

        _viewProcessor.SetSortStrategy(
            GetSelectedSortStrategy());

        List<TaskItem> visibleTasks =
            _viewProcessor.Process(_repository.GetAllTasks());

        listBoxTasks.Items.Clear();

        foreach (TaskItem task in visibleTasks)
        {
            listBoxTasks.Items.Add(task);
        }
    }

    private void comboBoxFilter_SelectedIndexChanged(
        object sender,
        EventArgs e)
    {
        ApplyFilter();
    }

    private void comboBoxSort_SelectedIndexChanged(
        object sender,
        EventArgs e)
    {
        ApplyFilter();
    }

    // ============================
    // Добавление задачи
    // ============================
    
    private void buttonAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(textBoxName.Text))
        {
            MessageBox.Show(
                "Введите название задачи!",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        DateTime? deadline = checkBoxHasDeadline.Checked
            ? dateTimePickerDeadline.Value
            : (DateTime?)null;

       
        TaskItem task;
        switch (comboBoxTaskType.SelectedIndex)
        {
            case 1:
               
                int UrgentPriority = Math.Max((int)numericPriority.Value, 4);
                DateTime? actualDeadline = deadline ?? DateTime.Now.AddHours(24);
                task = new SimpleTaskItem(
                textBoxName.Text,
                UrgentPriority,
                actualDeadline
                );
                task.IsUrgent = true;


                break;
            case 2:
               
                task = new RecurringTaskItem(
                textBoxName.Text,
                (int)numericPriority.Value,
                deadline,
                1
                );
                break;

            default:

                
                task = new SimpleTaskItem(
                textBoxName.Text,
                (int)numericPriority.Value,
                deadline
                );
                break;
        }



        _taskService.AddTask(task);

        textBoxName.Clear();
        checkBoxHasDeadline.Checked = false;

        ApplyFilter();
    }

    // ============================
    // Выполнение задачи
    // ============================

    private void btn_Done_Click(object sender, EventArgs e)
    {
        TaskItem? task =
            listBoxTasks.SelectedItem as TaskItem;

        if (task == null)
        {
            MessageBox.Show(
                "Выберите задачу",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        _taskService.ToggleDone(task.Id);
        
        ApplyFilter();
    }

    // ============================
    // Удаление задачи
    // ============================

    private void btn_Delete_Click(object sender, EventArgs e)
    {
        TaskItem? task =
            listBoxTasks.SelectedItem as TaskItem;

        if (task == null)
        {
            MessageBox.Show(
                "Выберите задачу",
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        bool deleted =
            _taskService.DeleteTask(task.Id);

        if (!deleted)
        {
            MessageBox.Show(
                "Удаление запрещено. Включите режим администратора.",
                "Доступ ограничен",
                MessageBoxButtons.OK,
                MessageBoxIcon.Stop);
        }

        ApplyFilter();
    }

    // ============================
    // Observer: события задач
    // ============================

    private void TaskService_TaskChanged(
        object? sender,
        TaskChangedEventArgs e)
    {
        if (chbx_Notifycation.Checked)
        {
            LogTask(sender, e);
            LogStatus(sender, e);
        }

        UpdateStatistics();
        ApplyFilter();
    }

    private void LogTask(
        object? sender,
        TaskChangedEventArgs e)
    {
        string message =
            e.Action +
            ": " 
             + e.Task.GetTaskBadge() +
            " «" + e.Task.Name + "»" +
            " (Приоритет: " + e.Task.Priority + ")";

        _logger.Log(message);

        LB_Log.Items.Add(message);
    }

    private void LogStatus(
        object? sender,
        TaskChangedEventArgs e)
    {
        lbl_Status.Text =
            e.Action + ": " +
            e.Task.Name +
            " | Приоритет: " +
            e.Task.Priority;
    }

    // ============================
    // Статистика
    // ============================

    private void UpdateStatistics()
    {
        _statsCalculator.Calculate(
            _repository.GetAllTasks());

        lbl_Stats.Text =
            _statsCalculator.GetSummary();
    }

    // ============================
    // Темы оформления
    // ============================

    private void ApplyTheme(IUiThemeFactory themeFactory)
    {
        IThemePalette palette =
            themeFactory.CreatePalette();

        ITaskStatusStyle statusStyle =
            themeFactory.CreateStatusStyle();

        TaskItem.CurrentStatusStyle = statusStyle;

        BackColor = palette.BackgroundColor;
        ForeColor = palette.ForegroundColor;

        ApplyThemeToControls(this, palette);
        ApplyFilter();
    }

    private void ApplyThemeToControls(
        Control parent,
        IThemePalette palette)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is ListBox ||
                control is TextBox ||
                control is ComboBox ||
                control is NumericUpDown ||
                control is DateTimePicker)
            {
                control.BackColor = palette.ControlColor;
                control.ForeColor = palette.ForegroundColor;
            }
            else if (control is Button)
            {
                control.BackColor = palette.AccentColor;
                control.ForeColor = palette.ForegroundColor;
            }
            else
            {
                control.ForeColor = palette.ForegroundColor;
            }

            if (control.HasChildren)
            {
                ApplyThemeToControls(control, palette);
            }
        }
    }

    private void comboBoxTheme_SelectedIndexChanged(
        object sender,
        EventArgs e)
    {
        IUiThemeFactory factory =
            comboBoxTheme.SelectedIndex == 1
                ? (IUiThemeFactory)new DarkThemeFactory()
                : new LightThemeFactory();

        ApplyTheme(factory);
    }

    // ============================
    // Режим администратора
    // ============================

    private void chbx_AdminMode_CheckedChanged(
        object sender,
        EventArgs e)
    {
        AppConfig.Instance.IsAdminMode =
            chbx_AdminMode.Checked;

        lbl_Status.Text =
            chbx_AdminMode.Checked
                ? "Режим администратора включён"
                : "Режим пользователя: удаление запрещено";
    }

    // ============================
    // Отчёты
    // ============================

    private void btn_Report_Click(object sender, EventArgs e)
    {
        IReportDevice device =
            comboBoxReportDevice.SelectedIndex == 0
                ? (IReportDevice)new MessageBoxReportDevice()
                : new LogListReportDevice(LB_Log);

        TaskReport report =
            comboBoxReportFormat.SelectedIndex == 0
                ? (TaskReport)new ShortTaskReport(device)
                : new DetailedTaskReport(device);

        report.ShowReport(_repository.GetAllTasks());
    }

    private void chbx_Notifycation_CheckedChanged(object sender, EventArgs e)
    {
        lbl_Status.Text =
            chbx_Notifycation.Checked
                ? "Уведомления включены"
                : "Уведомления выключены";

        if (_taskService == null)
            return;

        _taskService.TaskChanged -= TaskService_TaskChanged;

        if (chbx_Notifycation.Checked)
        {
            _taskService.TaskChanged += TaskService_TaskChanged;
        }
    }

    // ============================
    // Загрузка формы
    // ============================

    private void Form1_Load(object sender, EventArgs e)
    {
        UpdateStatistics();
        ApplyFilter();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        _dbContext.Dispose();
    }
}