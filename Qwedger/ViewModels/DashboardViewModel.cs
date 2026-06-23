using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Qwedger.Models;
using Qwedger.Services;

namespace Qwedger.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly IConfigManager _configManager;
    private AppSettings _appSettings;
    private object _currentView;

    public DashboardViewModel(IConfigManager configManager, WidgetViewModel widgetViewModel, ThemeService themeService, HistoryDatabase historyDb)
    {
        _configManager = configManager;
        _appSettings = _configManager.GetSettings();
        Widgets = new ObservableCollection<WidgetConfig>(_configManager.GetAllWidgets());

        OverviewVM = new OverviewViewModel(widgetViewModel);
        WidgetsVM = new WidgetsConfigViewModel(this);
        ThemesVM = new ThemesViewModel(themeService);
        HistoryVM = new HistoryViewModel(historyDb);
        SettingsVM = new SettingsViewModel(configManager);

        _currentView = OverviewVM; // Default view

        NavigateCommand = new RelayCommand(Navigate);
        DeleteWidgetCommand = new RelayCommand(async (param) => 
        {
            if (param is WidgetConfig widget)
            {
                Widgets.Remove(widget);
                await _configManager.DeleteWidgetAsync(widget.Id);
            }
        });
    }

    public OverviewViewModel OverviewVM { get; }
    public WidgetsConfigViewModel WidgetsVM { get; }
    public ThemesViewModel ThemesVM { get; }
    public HistoryViewModel HistoryVM { get; }
    public SettingsViewModel SettingsVM { get; }

    public object CurrentView
    {
        get => _currentView;
        set
        {
            _currentView = value;
            OnPropertyChanged();
        }
    }

    public ICommand NavigateCommand { get; }
    public ICommand DeleteWidgetCommand { get; }

    private void Navigate(object? parameter)
    {
        if (parameter is string viewName)
        {
            switch (viewName)
            {
                case "Overview": CurrentView = OverviewVM; break;
                case "Widgets": CurrentView = WidgetsVM; break;
                case "Themes": CurrentView = ThemesVM; break;
                case "History": CurrentView = HistoryVM; break;
                case "Settings": CurrentView = SettingsVM; break;
            }
        }
    }

    public AppSettings GlobalSettings
    {
        get => _appSettings;
        set
        {
            _appSettings = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<WidgetConfig> Widgets { get; }

    public async Task SaveAsync()
    {
        await _configManager.SaveSettingsAsync(_appSettings);
        foreach (var widget in Widgets)
        {
            await _configManager.SaveWidgetAsync(widget);
        }
    }
}
