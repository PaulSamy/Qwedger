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
    private readonly Dictionary<string, int> _apiFailures = new();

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
                string title = cfg.Name;
                if (string.IsNullOrWhiteSpace(title))
                {
                    if (!isApi)
                    {
                        if (cfg.Sensor?.ToUpper() == "RAM") title = "RAM MEMORY:";
                        else if (cfg.Sensor?.ToUpper() == "CPU") title = "CPU USAGE:";
                        else if (cfg.Sensor?.ToUpper() == "GPU") title = "GPU USAGE:";
                        else title = cfg.Sensor?.ToUpper() + ":";
                    }
                    else
                    {
                        title = "Unknown";
                    }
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
                    TitleColor = cfg.TitleColor ?? cfg.AccentColor ?? settings.AccentColor,
                    TextColor = cfg.TextColor ?? settings.TextColor,
                    SubtextColor = cfg.SubtextColor ?? settings.SubtextColor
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
            else if (widget.Sensor?.ToUpper().StartsWith("DISK") == true)
            {
                var parts = widget.Sensor.Split(':');
                var driveLetter = parts.Length > 1 ? parts[1].ToUpper().Replace("\\", "") : "C";
                if (!driveLetter.EndsWith(":\\")) driveLetter += ":\\";

                try
                {
                    var drive = new System.IO.DriveInfo(driveLetter);
                    if (drive.IsReady)
                    {
                        var total = drive.TotalSize;
                        var free = drive.AvailableFreeSpace;
                        var used = total - free;
                        var percent = (double)used / total * 100;
                        
                        widget.Value = $"{Math.Round(percent, 0)}%";
                        widget.Progress = percent;
                        widget.SubValue = $"{Math.Round(free / 1e9, 1)} GB Free of {Math.Round(total / 1e9, 1)} GB";
                        _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, percent, $"Drive {driveLetter}");
                    }
                }
                catch { }
            }
        }
    }

    private async Task UpdateApiMetrics(CancellationToken token)
    {
        var apiWidgets = _viewModel.Widgets.Where(w => w.IsApi && w.Type == "ApiMonitor").ToList();
        foreach (var widget in apiWidgets)
        {
            if (string.IsNullOrEmpty(widget.Url)) continue;
            bool success = false;
            try
            {
                var response = await _httpClient.GetAsync(widget.Url, token);
                success = response.IsSuccessStatusCode;
            }
            catch { }

            HandleApiResult(widget, success);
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
            bool success = false;
            long rtt = 0;
            try
            {
                var reply = await ping.SendPingAsync(widget.Url, 2000);
                success = reply.Status == IPStatus.Success;
                rtt = reply.RoundtripTime;
            }
            catch { }

            HandleApiResult(widget, success);
            if (success)
            {
                _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, rtt, "Ping ms");
            }
        }
    }

    private void HandleApiResult(WidgetItemViewModel widget, bool success)
    {
        if (success)
        {
            _apiFailures[widget.Id] = 0;
            widget.IsAlive = true;
            _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, 1, "Alive Status");
        }
        else
        {
            var fails = _apiFailures.GetValueOrDefault(widget.Id, 0) + 1;
            _apiFailures[widget.Id] = fails;
            if (fails >= 3)
            {
                widget.IsAlive = false;
                _ = _historyDb.SaveWidgetHistoryAsync(widget.Id, 0, "Alive Status");
            }
        }
    }

    public override void Dispose()
    {
        _computer.Close();
        base.Dispose();
    }
}
