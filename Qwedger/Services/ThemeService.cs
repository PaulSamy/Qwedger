using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Qwedger.Models;

namespace Qwedger.Services;

public class ThemeService
{
    private readonly IStorageService _storage;
    private Theme _currentTheme = new Theme();
    private readonly Dictionary<string, Theme> _themes = new();

    public ThemeService(IStorageService storage)
    {
        _storage = storage;
    }

    public async Task LoadThemesAsync()
    {
        var themeFiles = _storage.ListFiles("Themes");
        
        foreach (var file in themeFiles)
        {
            var theme = await _storage.LoadAsync<Theme>(file, "Themes");
            if (theme != null)
            {
                _themes[theme.Id] = theme;
            }
        }

        // Create default themes if none exist
        if (!_themes.Any())
        {
            await CreateDefaultThemesAsync();
        }
    }

    public Theme? GetTheme(string id) => _themes.GetValueOrDefault(id);
    public Theme GetCurrentTheme() => _currentTheme;
    public IEnumerable<Theme> GetAllThemes() => _themes.Values;
    
    public async Task SetThemeAsync(string id)
    {
        if (_themes.TryGetValue(id, out var theme))
        {
            _currentTheme = theme;
            
            // Apply theme to application
            ApplyThemeToApplication(theme);
            
            // Save preference
            var settings = await _storage.LoadAsync<AppSettings>("settings.json") ?? new AppSettings();
            settings.Theme = id;
            await _storage.SaveAsync("settings.json", settings);
        }
    }

    public async Task<Theme> CreateThemeAsync(string name, bool isDark)
    {
        var theme = new Theme
        {
            Id = Guid.NewGuid().ToString(),
            Name = name,
            IsDark = isDark,
            Colors = isDark ? GetDarkColors() : GetLightColors()
        };
        
        _themes[theme.Id] = theme;
        await _storage.SaveAsync($"{theme.Id}.json", theme, "Themes");
        return theme;
    }

    private async Task CreateDefaultThemesAsync()
    {
        var dark = new Theme
        {
            Id = "dark",
            Name = "Matte Dark",
            IsDark = true,
            Colors = GetDarkColors()
        };
        
        var light = new Theme
        {
            Id = "light",
            Name = "Light Glass",
            IsDark = false,
            Colors = GetLightColors()
        };

        var cyberpunk = new Theme
        {
            Id = "cyberpunk",
            Name = "Cyberpunk",
            IsDark = true,
            Colors = GetCyberpunkColors()
        };
        
        await _storage.SaveAsync("dark.json", dark, "Themes");
        await _storage.SaveAsync("light.json", light, "Themes");
        await _storage.SaveAsync("cyberpunk.json", cyberpunk, "Themes");
        
        _themes["dark"] = dark;
        _themes["light"] = light;
        _themes["cyberpunk"] = cyberpunk;
    }

    private Dictionary<string, string> GetDarkColors() => new()
    {
        ["MatteBg"] = "#151515",
        ["CardBg"] = "#1C1C1E",
        ["InputBg"] = "#1A1A1C",
        ["TextPrimary"] = "#F0F0F0",
        ["TextSecondary"] = "#888888",
        ["BorderMuted"] = "#333333"
    };

    private Dictionary<string, string> GetLightColors() => new()
    {
        ["MatteBg"] = "#F9F9F9",
        ["CardBg"] = "#FFFFFF",
        ["InputBg"] = "#EAEAEA",
        ["TextPrimary"] = "#111111",
        ["TextSecondary"] = "#666666",
        ["BorderMuted"] = "#D0D0D0"
    };

    private Dictionary<string, string> GetCyberpunkColors() => new()
    {
        ["MatteBg"] = "#0D0A20",
        ["CardBg"] = "#161138",
        ["InputBg"] = "#090616",
        ["TextPrimary"] = "#00FFCC",
        ["TextSecondary"] = "#FF0055",
        ["BorderMuted"] = "#00FFCC"
    };

    private void ApplyThemeToApplication(Theme theme)
    {
        // Apply colors to WPF application resources
        if (System.Windows.Application.Current == null) return;

        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            foreach (var color in theme.Colors)
            {
                try
                {
                    var convertedColor = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color.Value);
                    var brush = new SolidColorBrush(convertedColor);
                    
                    if (System.Windows.Application.Current.Resources.Contains(color.Key))
                    {
                        System.Windows.Application.Current.Resources[color.Key] = brush;
                    }
                    else
                    {
                        System.Windows.Application.Current.Resources.Add(color.Key, brush);
                    }
                }
                catch
                {
                    // Ignore invalid colors
                }
            }
        });
    }
}
