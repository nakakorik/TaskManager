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
