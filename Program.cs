namespace TaskManager_new;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowFatal(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            ShowFatal(e.ExceptionObject as Exception);

        try
        {
            Application.Run(new Form1());
        }
        catch (Exception ex)   // ошибки в конструкторе Form1 (например, БД недоступна)
        {
            ShowFatal(ex);
        }
    }

    private static void ShowFatal(Exception? ex)
    {
        MessageBox.Show(
            "Ошибка: " + (ex?.Message ?? "неизвестная ошибка") +
            "\n\nПроверьте, что SQL Server (SQLEXPRESS) запущен, " +
            "а база создана (dotnet ef database update).",
            "TaskManager",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}