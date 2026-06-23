using System;
using System.Diagnostics;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Qwedger.Services;
using Qwedger.ViewModels;

namespace Qwedger;

public partial class App : System.Windows.Application
{
    private static System.Threading.Mutex _mutex = null;
    private IHost _host;
    private System.Windows.Forms.NotifyIcon _notifyIcon;
    private DashboardWindow _dashboardWindow;

    public App()
    {
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddSingleton<IStorageService, FileStorageService>();
                services.AddSingleton<IConfigManager, ConfigManager>();
                services.AddSingleton<ThemeService>();
                services.AddSingleton<HistoryDatabase>();
                
                services.AddSingleton<WidgetViewModel>();
                services.AddSingleton<WidgetEngineService>();
                services.AddHostedService(provider => provider.GetRequiredService<WidgetEngineService>());
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        const string appName = "QwedgerSingleInstanceApp";
        bool createdNew;

        _mutex = new System.Threading.Mutex(true, appName, out createdNew);

        if (!createdNew)
        {
            // App is already running! Exiting the application
            System.Windows.Application.Current.Shutdown();
            return;
        }

        base.OnStartup(e);

        // Load configs
        var configManager = _host.Services.GetRequiredService<IConfigManager>();
        await configManager.LoadAllConfigsAsync();
        
        var themeService = _host.Services.GetRequiredService<ThemeService>();
        await themeService.LoadThemesAsync();
        var settings = configManager.GetSettings();
        await themeService.SetThemeAsync(settings.Theme);

        SetupSystemTray();

        await _host.StartAsync();

        var viewModel = _host.Services.GetRequiredService<WidgetViewModel>();

        foreach (var screen in System.Windows.Forms.Screen.AllScreens)
        {
            var widget = new WidgetWindow();
            widget.DataContext = viewModel;
            
            widget.WindowStartupLocation = WindowStartupLocation.Manual;
            widget.Left = screen.WorkingArea.Left;
            widget.Top = screen.WorkingArea.Top;
            
            widget.Show();
            widget.ApplyPositioning();
        }
    }

    private void SetupSystemTray()
    {
        _notifyIcon = new System.Windows.Forms.NotifyIcon();
        
        var iconStream = System.Windows.Application.GetResourceStream(new Uri("pack://application:,,,/AppIcon.ico"))?.Stream;
        if (iconStream != null)
        {
            _notifyIcon.Icon = new System.Drawing.Icon(iconStream);
        }
        else
        {
            _notifyIcon.Icon = System.Drawing.SystemIcons.Information;
        }
        
        _notifyIcon.Visible = true;
        _notifyIcon.Text = "Qwedger Dashboard";

        var contextMenu = new System.Windows.Forms.ContextMenuStrip();
        
        contextMenu.Items.Add("Open Dashboard", null, (s, e) => 
        {
            ShowDashboard();
        });
        
        contextMenu.Items.Add("Reload", null, (s, e) => 
        {
            var engine = _host.Services.GetRequiredService<WidgetEngineService>();
            engine.ReloadConfig();
        });
        
        contextMenu.Items.Add(new System.Windows.Forms.ToolStripSeparator());
        
        contextMenu.Items.Add("Exit", null, (s, e) => 
        {
            Shutdown();
        });

        _notifyIcon.ContextMenuStrip = contextMenu;
        
        _notifyIcon.DoubleClick += (s, e) => 
        {
            ShowDashboard();
        };
    }

    private void ShowDashboard()
    {
        if (_dashboardWindow == null || !_dashboardWindow.IsLoaded)
        {
            var configManager = _host.Services.GetRequiredService<IConfigManager>();
            var engineService = _host.Services.GetRequiredService<WidgetEngineService>();
            var widgetVM = _host.Services.GetRequiredService<WidgetViewModel>();
            var themeService = _host.Services.GetRequiredService<ThemeService>();
            var historyDb = _host.Services.GetRequiredService<HistoryDatabase>();
            _dashboardWindow = new DashboardWindow(configManager, engineService, widgetVM, themeService, historyDb);
            _dashboardWindow.Closed += (s, args) => _dashboardWindow = null;
            _dashboardWindow.Show();
        }
        else
        {
            if (_dashboardWindow.WindowState == WindowState.Minimized)
                _dashboardWindow.WindowState = WindowState.Normal;
            _dashboardWindow.Activate();
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        _notifyIcon?.Dispose();
        await _host.StopAsync();
        _host.Dispose();
        base.OnExit(e);
    }
}
