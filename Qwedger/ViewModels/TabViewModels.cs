using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Qwedger.Models;
using Qwedger.Services;

namespace Qwedger.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class OverviewViewModel : BaseViewModel 
{ 
    public WidgetViewModel LiveStats { get; }
    public OverviewViewModel(WidgetViewModel liveStats) { LiveStats = liveStats; }
}

public class WidgetsConfigViewModel : BaseViewModel 
{ 
    public DashboardViewModel Parent { get; }
    public ICommand OpenWidgetsFileCommand { get; }

    public WidgetsConfigViewModel(DashboardViewModel parent) 
    { 
        Parent = parent; 
        
        OpenWidgetsFileCommand = new RelayCommand((_) => 
        {
            // Widgets are stored in individual files under Config/Widgets/ or all in a single config
            // The user asked about "widgets.json" which might not be used, but let's open the config folder
            var path = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "Qwedger", "Config", "Widgets");
            if (!System.IO.Directory.Exists(path)) System.IO.Directory.CreateDirectory(path);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{path}\"",
                UseShellExecute = true
            });
        });
    }
}

public class ThemesViewModel : BaseViewModel 
{ 
    private readonly ThemeService _themeService;

    public ObservableCollection<Theme> AvailableThemes { get; }
    public ICommand SetThemeCommand { get; }

    public ThemesViewModel(ThemeService themeService) 
    { 
        _themeService = themeService;
        AvailableThemes = new ObservableCollection<Theme>(_themeService.GetAllThemes());

        SetThemeCommand = new RelayCommand(async (param) => 
        {
            if (param is string themeId)
            {
                await _themeService.SetThemeAsync(themeId);
            }
        });
    }
}

public class HistoryViewModel : BaseViewModel 
{ 
    private readonly HistoryDatabase _historyDb;
    private ObservableCollection<HistoricalData> _historyLog = new();
    
    public ObservableCollection<HistoricalData> HistoryLog 
    {
        get => _historyLog;
        set { _historyLog = value; OnPropertyChanged(); }
    }

    public ICommand LoadHistoryCommand { get; }
    public ICommand ClearHistoryCommand { get; }

    public HistoryViewModel(HistoryDatabase historyDb) 
    { 
        _historyDb = historyDb;
        
        LoadHistoryCommand = new RelayCommand(async (_) => 
        {
            var data = await _historyDb.GetAllHistoryAsync(System.TimeSpan.FromDays(7));
            HistoryLog = new ObservableCollection<HistoricalData>(data);
        });

        ClearHistoryCommand = new RelayCommand(async (_) => 
        {
            await _historyDb.CleanupOldDataAsync(0); // Keeps 0 days
            var data = await _historyDb.GetAllHistoryAsync(System.TimeSpan.FromDays(7));
            HistoryLog = new ObservableCollection<HistoricalData>(data);
        });
    }
}
public class SettingsViewModel : BaseViewModel 
{ 
    private readonly IConfigManager _configManager;
    private AppSettings _settings;

    public AppSettings Settings 
    {
        get => _settings;
        set { _settings = value; OnPropertyChanged(); }
    }

    public ICommand SaveCommand { get; }
    public ICommand OpenSettingsFileCommand { get; }
    public ICommand OpenProfilesFileCommand { get; }

    public SettingsViewModel(IConfigManager configManager) 
    { 
        _configManager = configManager;
        _settings = _configManager.GetSettings();

        SaveCommand = new RelayCommand(async (_) => 
        {
            await _configManager.SaveSettingsAsync(_settings);
        });

        OpenSettingsFileCommand = new RelayCommand((_) => 
        {
            var path = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "Qwedger", "Config", "settings.json");
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "notepad.exe",
                Arguments = $"\"{path}\"",
                UseShellExecute = true
            });
        });

        OpenProfilesFileCommand = new RelayCommand((_) => 
        {
            var path = System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "Qwedger", "Config", "profiles.json");
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "notepad.exe",
                Arguments = $"\"{path}\"",
                UseShellExecute = true
            });
        });
    }
}
