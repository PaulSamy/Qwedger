using System;
using System.Collections.Generic;

namespace Qwedger.Models;

public class WidgetConfig
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Type { get; set; } = string.Empty;
    public string Name { get; set; } = "New Widget";
    public WidgetPosition Position { get; set; } = new();
    public WidgetSize Size { get; set; } = new();
    public int RefreshRateMs { get; set; } = 1000;
    public bool IsEnabled { get; set; } = true;
    public bool AlwaysOnTop { get; set; } = true;
    public double Opacity { get; set; } = 1.0;
    public Dictionary<string, object> Settings { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Standard properties for our specific widget types
    public string? Url { get; set; }
    public string? Sensor { get; set; }
    public string? AccentColor { get; set; }
    public string? TitleColor { get; set; }
    public string? TextColor { get; set; }
    public string? SubtextColor { get; set; }
}

public class WidgetPosition
{
    public double X { get; set; }
    public double Y { get; set; }
}

public class WidgetSize
{
    public double Width { get; set; } = 200;
    public double Height { get; set; } = 150;
}
