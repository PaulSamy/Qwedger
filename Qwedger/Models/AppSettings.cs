namespace Qwedger.Models;

public class AppSettings
{
    public string Theme { get; set; } = "dark";
    public bool AutoStart { get; set; } = false;
    public bool MinimizeToTray { get; set; } = true;
    public int UpdateIntervalMs { get; set; } = 1000;
    public bool ClickThrough { get; set; } = false;
    public double GlobalOpacity { get; set; } = 1.0;
    public HotkeySettings Hotkeys { get; set; } = new();
    public PerformanceSettings Performance { get; set; } = new();

    public string Position { get; set; } = "TopRight";
    public int OffsetX { get; set; } = 0;
    public int OffsetY { get; set; } = 0;
    public string AccentColor { get; set; } = "#00BFFF";
    public string TextColor { get; set; } = "#FFFFFF";
    public string SubtextColor { get; set; } = "#888888";
    public string FontFamily { get; set; } = "Segoe UI";
    
    public bool EnableWidgetBackground { get; set; } = true;
    public string BgGradientStart { get; set; } = "#33000000";
    public string BgGradientEnd { get; set; } = "#66000000";
    public double BackgroundOpacity { get; set; } = 0.8;
    
    public class HotkeySettings
    {
        public string ToggleWidgets { get; set; } = "Ctrl+Alt+W";
        public string RefreshAll { get; set; } = "Ctrl+Alt+R";
        public string OpenDashboard { get; set; } = "Ctrl+Alt+D";
        public string OpenSettings { get; set; } = "Ctrl+Alt+S";
        public string Quit { get; set; } = "Ctrl+Alt+Q";
    }
    
    public class PerformanceSettings
    {
        public int CpuUpdateInterval { get; set; } = 500;
        public int GpuUpdateInterval { get; set; } = 1000;
        public int NetworkUpdateInterval { get; set; } = 200;
        public int WeatherUpdateInterval { get; set; } = 300000; // 5 min
        public bool LowPerformanceMode { get; set; } = false;
        public int MaxWidgets { get; set; } = 20;
    }
}
