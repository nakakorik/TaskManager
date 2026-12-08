using System.Drawing;

namespace TaskManager_new.Forms;

// ============================
// Abstract Factory: интерфейсы
// ============================

public interface IThemePalette
{
    Color BackgroundColor { get; }
    Color ControlColor { get; }
    Color ForegroundColor { get; }
    Color AccentColor { get; }
    Color CompletedColor { get; }
    Color OverdueColor { get; }
}

public interface ITaskStatusStyle
{
    string FormatStatus(bool isDone);
}

public interface IUiThemeFactory
{
    IThemePalette CreatePalette();
    ITaskStatusStyle CreateStatusStyle();
}

// ============================
// Светлая тема
// ============================

public class LightThemePalette : IThemePalette
{
    public Color BackgroundColor
    {
        get { return Color.WhiteSmoke; }
    }

    public Color ControlColor
    {
        get { return Color.White; }
    }

    public Color ForegroundColor
    {
        get { return Color.Black; }
    }

    public Color AccentColor
    {
        get { return Color.LightSteelBlue; }
    }

    public Color CompletedColor
    {
        get { return Color.ForestGreen; }
    }

    public Color OverdueColor
    {
        get { return Color.IndianRed; }
    }
}

public class LightStatusStyle : ITaskStatusStyle
{
    public string FormatStatus(bool isDone)
    {
        return isDone ? "[✓]" : "[ ]";
    }
}

public class LightThemeFactory : IUiThemeFactory
{
    public IThemePalette CreatePalette()
    {
        return new LightThemePalette();
    }

    public ITaskStatusStyle CreateStatusStyle()
    {
        return new LightStatusStyle();
    }
}

// ============================
// Тёмная тема
// ============================

public class DarkThemePalette : IThemePalette
{
    public Color BackgroundColor
    {
        get { return Color.FromArgb(35, 35, 40); }
    }

    public Color ControlColor
    {
        get { return Color.FromArgb(50, 50, 58); }
    }

    public Color ForegroundColor
    {
        get { return Color.WhiteSmoke; }
    }

    public Color AccentColor
    {
        get { return Color.FromArgb(75, 110, 160); }
    }

    public Color CompletedColor
    {
        get { return Color.LightGreen; }
    }

    public Color OverdueColor
    {
        get { return Color.LightCoral; }
    }
}

public class DarkStatusStyle : ITaskStatusStyle
{
    public string FormatStatus(bool isDone)
    {
        return isDone ? "[✓]" : "[ ]";
    }
}

public class DarkThemeFactory : IUiThemeFactory
{
    public IThemePalette CreatePalette()
    {
        return new DarkThemePalette();
    }

    public ITaskStatusStyle CreateStatusStyle()
    {
        return new DarkStatusStyle();
    }
}