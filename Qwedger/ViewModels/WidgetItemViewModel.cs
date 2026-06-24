using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Qwedger.ViewModels;

public class WidgetItemViewModel : INotifyPropertyChanged
{
    private string _title = "";
    private string _value = "";
    private string _subValue = "";
    private double _progress = 0;
    private bool _isApi = false;
    private bool _isAlive = false;

    private string _accentColor = "#00BFFF";
    public string AccentColor
    {
        get => _accentColor;
        set { _accentColor = value; OnPropertyChanged(); }
    }

    private string _titleColor = "#00BFFF";
    public string TitleColor
    {
        get => _titleColor;
        set { _titleColor = value; OnPropertyChanged(); }
    }

    private string _textColor = "#FFFFFF";
    public string TextColor
    {
        get => _textColor;
        set { _textColor = value; OnPropertyChanged(); }
    }

    private string _subtextColor = "#888888";
    public string SubtextColor
    {
        get => _subtextColor;
        set { _subtextColor = value; OnPropertyChanged(); }
    }

    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(); }
    }

    public string Value
    {
        get => _value;
        set { _value = value; OnPropertyChanged(); }
    }

    public string SubValue
    {
        get => _subValue;
        set { _subValue = value; OnPropertyChanged(); }
    }

    public double Progress
    {
        get => _progress;
        set { _progress = value; OnPropertyChanged(); }
    }

    public bool IsApi
    {
        get => _isApi;
        set { _isApi = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsHardware)); }
    }

    public bool IsHardware => !IsApi;

    public bool IsAlive
    {
        get => _isAlive;
        set { _isAlive = value; OnPropertyChanged(); }
    }

    public string Type { get; set; } = "";
    public string Id { get; set; } = "";
    public string? Url { get; set; }
    public string? Sensor { get; set; }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
