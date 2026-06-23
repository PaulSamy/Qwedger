using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Qwedger.Models;

namespace Qwedger.Services;

public class ConfigManager : IConfigManager
{
    private readonly IStorageService _storage;
    private AppSettings _settings = new();
    private readonly Dictionary<string, WidgetConfig> _widgets = new();
    private List<WidgetProfile> _profiles = new();

    public ConfigManager(IStorageService storage)
    {
        _storage = storage;
        // Since constructor cannot be async, we will call LoadAllConfigsAsync separately or use a factory.
        // For WPF, it's typically loaded during OnStartup.
    }

    public async Task LoadAllConfigsAsync()
    {
        // Load global settings
        _settings = await _storage.LoadAsync<AppSettings>("settings.json") ?? new AppSettings();
        
        // Load all widget configs
        var widgetFiles = _storage.ListFiles("Widgets");
        foreach (var file in widgetFiles)
        {
            var config = await _storage.LoadAsync<WidgetConfig>(file, "Widgets");
            if (config != null && !string.IsNullOrEmpty(config.Id))
            {
                _widgets[config.Id] = config;
            }
        }
        
        // Load profiles
        _profiles = await _storage.LoadAsync<List<WidgetProfile>>("profiles.json") ?? new List<WidgetProfile>();
        
        // Ensure default profile exists
        if (!_profiles.Any())
        {
            var defaultProfile = new WidgetProfile { Name = "Default", IsActive = true };
            _profiles.Add(defaultProfile);
            await SaveProfilesAsync();
        }
    }

    public AppSettings GetSettings() => _settings;
    
    public async Task SaveSettingsAsync(AppSettings settings)
    {
        _settings = settings;
        await _storage.SaveAsync("settings.json", settings);
    }

    public List<WidgetConfig> GetAllWidgets() => _widgets.Values.ToList();
    
    public WidgetConfig? GetWidget(string id) => _widgets.GetValueOrDefault(id);
    
    public async Task SaveWidgetAsync(WidgetConfig config)
    {
        _widgets[config.Id] = config;
        await _storage.SaveAsync($"{config.Id}.json", config, "Widgets");
    }
    
    public async Task DeleteWidgetAsync(string id)
    {
        if (_widgets.Remove(id))
        {
            _storage.Delete($"{id}.json", "Widgets");
        }
    }

    public async Task<List<WidgetProfile>> GetProfilesAsync() => await Task.FromResult(_profiles);
    
    public async Task SaveProfilesAsync()
    {
        await _storage.SaveAsync("profiles.json", _profiles);
    }

    public async Task ActivateProfileAsync(string profileId)
    {
        foreach (var profile in _profiles)
        {
            profile.IsActive = profile.Id == profileId;
        }
        await SaveProfilesAsync();
    }

    public List<WidgetConfig> GetWidgetsForProfile(string profileId)
    {
        var profile = _profiles.FirstOrDefault(p => p.Id == profileId);
        if (profile == null) return new List<WidgetConfig>();
        
        return profile.WidgetIds
            .Where(id => _widgets.ContainsKey(id))
            .Select(id => _widgets[id])
            .ToList();
    }
}
