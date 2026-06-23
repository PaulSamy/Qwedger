using System.Windows;
using Qwedger.Models;
using Qwedger.Services;
using Qwedger.ViewModels;

namespace Qwedger;

public partial class DashboardWindow : Window
{
    private IConfigManager _configManager;
    private WidgetEngineService _engineService;
    private DashboardViewModel _viewModel;

    public DashboardWindow(IConfigManager configManager, WidgetEngineService engineService, WidgetViewModel widgetViewModel, ThemeService themeService, HistoryDatabase historyDb)
    {
        InitializeComponent();
        
        _configManager = configManager;
        _engineService = engineService;
        
        _viewModel = new DashboardViewModel(_configManager, widgetViewModel, themeService, historyDb);
        this.DataContext = _viewModel;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        this.WindowState = WindowState.Minimized;
    }

    private void Window_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ChangedButton == System.Windows.Input.MouseButton.Left)
            this.DragMove();
    }

    private async void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        await _viewModel.SaveAsync();
        _engineService.ReloadConfig();
        
        System.Windows.MessageBox.Show(this, "Settings saved and applied successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
