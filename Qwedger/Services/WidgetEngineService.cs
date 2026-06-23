using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using LibreHardwareMonitor.Hardware;
using Microsoft.Extensions.Hosting;
using Qwedger.Models;
using Qwedger.ViewModels;

namespace Qwedger.Services;

public class WidgetEngineService : BackgroundService
{
    private readonly WidgetViewModel _viewModel;
    private readonly IConfigManager _configManager;
    private readonly HistoryDatabase _historyDb;
    private readonly Computer _computer;
    private readonly HttpClient _httpClient;

    public WidgetEngineService(WidgetViewModel viewModel, IConfigManager configManager, HistoryDatabase historyDb)
    {
        _viewModel = viewModel;
        _configManager = configManager;
        _historyDb = historyDb;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        _computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsStorageEnabled = true
        };
        try { _computer.Open(); } catch { }
    }

    public void ReloadConfig()
    {
        var settings = _configManager.GetSettings();
        var widgets = _configManager.GetAllWidgets();
        
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            _viewModel.GlobalSettings = settings;
            _viewModel.Widgets.Clear();
            foreach (var cfg in widgets)
            {
                if (!cfg.IsEnabled) continue;

                bool isApi = cfg.Type == "ApiMonitor" || cfg.Type == "PingMonitor";
                string title = cfg.Name ?? "Unknown";
                if (!isApi)
                {
                    if (cfg.Sensor?.ToUpper() == "RAM") title = "RAM MEMORY:";
                    else if (cfg.Sensor?.ToUpper() == "CPU") title = "CPU USAGE:";
                    else if (cfg.Sensor?.ToUpper() == "GPU") title = "GPU USAGE:";
                    else title = cfg.Sensor?.ToUpper() + ":";
                }

                _viewModel.Widgets.Add(new WidgetItemViewModel
                {
                    Id = cfg.Id,
                    Title = title,
                    Type = cfg.Type,
                    Sensor = cfg.Sensor,
                    Url = cfg.Url,
                    IsApi = isApi,
                    AccentColor = cfg.AccentColor ?? settings.AccentColor,
                    TextColor = settings.TextColor,
                    SubtextColor = settings.SubtextColor
                });
            }

            foreach (var window in System.Windows.Application.Current.Windows)
            {
                if (window is WidgetWindow ww)
                {
                    ww.ApplyPositioning();
                }
            }
        });
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        ReloadConfig();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await UpdateHardwareMetricsAsync();
                await UpdateApiMetrics(stoppingToken);
                await UpdatePingMetrics(stoppingToken);
            }
            catch { }
            
            await Task.Delay(2000, stoppingToken);
        }
    }

    private async Task UpdateHardwareMetricsAsync()
    {
        foreach (var hardware in _computer.Hardware)
        {
            hardware.Update();
        }

        var hardwareWidgets = _viewModel.Widgets.Where(w => w.IsHardware).ToList();
        
        foreach (var widget in hardwareWidgets)
        {
            if (widget.Sensor?.ToUpper() == "CPU")
            {
                var cpu = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Cpu);
                var load = cpu?.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Load && s.Name.Contains("Total"));
                if (load?.Value != null)
                {
                    widget.Value = $"{Math.Round(load.Value.Value, 0)}%";
                    widget.Progress = load.Value.Value;
                    _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, load.Value.Value, widget.Sensor);
                }
            }
            else if (widget.Sensor?.ToUpper() == "RAM")
            {
                var ram = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Memory);
                var used = ram?.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Data && s.Name == "Memory Used");
                var avail = ram?.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Data && s.Name == "Memory Available");
                if (used?.Value != null && avail?.Value != null)
                {
                    var total = used.Value.Value + avail.Value.Value;
                    var percent = (used.Value.Value / total) * 100;
                    widget.Value = $"{Math.Round(percent, 0)}%";
                    widget.SubValue = $"{Math.Round(avail.Value.Value, 1)} GB Free of {Math.Round(total, 1)} GB";
                    widget.Progress = percent;
                    _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, percent, "Memory Used %");
                }
            }
            else if (widget.Sensor?.ToUpper() == "GPU")
            {
                var gpu = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.GpuNvidia || h.HardwareType == HardwareType.GpuAmd);
                var load = gpu?.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Load && s.Name == "GPU Core");
                if (load?.Value != null)
                {
                    widget.Value = $"{Math.Round(load.Value.Value, 0)}%";
                    widget.Progress = load.Value.Value;
                    _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, load.Value.Value, widget.Sensor);
                }
            }
            else if (widget.Sensor?.ToUpper() == "DISK")
            {
                var disk = _computer.Hardware.FirstOrDefault(h => h.HardwareType == HardwareType.Storage);
                if (disk != null)
                {
                    var load = disk.Sensors.FirstOrDefault(s => s.SensorType == SensorType.Load);
                    if (load?.Value != null)
                    {
                        widget.Value = $"{Math.Round(load.Value.Value, 0)}%";
                        widget.Progress = load.Value.Value;
                        widget.Title = $"DISK {disk.Name}:".ToUpper();
                        _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, load.Value.Value, disk.Name);
                    }
                }
            }
        }
    }

    private async Task UpdateApiMetrics(CancellationToken token)
    {
        var apiWidgets = _viewModel.Widgets.Where(w => w.IsApi && w.Type == "ApiMonitor").ToList();
        foreach (var widget in apiWidgets)
        {
            if (string.IsNullOrEmpty(widget.Url)) continue;
            try
            {
                var response = await _httpClient.GetAsync(widget.Url, token);
                widget.IsAlive = response.IsSuccessStatusCode;
                _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, widget.IsAlive ? 1 : 0, "Api Alive Status");
            }
            catch
            {
                widget.IsAlive = false;
            }
        }
    }

    private async Task UpdatePingMetrics(CancellationToken token)
    {
        var pingWidgets = _viewModel.Widgets.Where(w => w.Type == "PingMonitor").ToList();
        if (!pingWidgets.Any()) return;
        
        using var ping = new Ping();
        foreach (var widget in pingWidgets)
        {
            if (string.IsNullOrEmpty(widget.Url)) continue;
            try
            {
                var reply = await ping.SendPingAsync(widget.Url, 2000);
                widget.IsAlive = reply.Status == IPStatus.Success;
                if (widget.IsAlive)
                {
                    _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, reply.RoundtripTime, "Ping ms");
                }
            }
            catch
            {
                widget.IsAlive = false;
            }
        }
    }

    public override void Dispose()
    {
        _computer.Close();
        base.Dispose();
    }
}
