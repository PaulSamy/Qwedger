using System.Collections.Generic;
using System.Threading.Tasks;
using Qwedger.Models;

namespace Qwedger.Services;

public interface IConfigManager
{
    Task LoadAllConfigsAsync();
    AppSettings GetSettings();
    Task SaveSettingsAsync(AppSettings settings);
    List<WidgetConfig> GetAllWidgets();
    WidgetConfig? GetWidget(string id);
    Task SaveWidgetAsync(WidgetConfig config);
    Task DeleteWidgetAsync(string id);
    Task<List<WidgetProfile>> GetProfilesAsync();
    Task SaveProfilesAsync();
    Task ActivateProfileAsync(string profileId);
    List<WidgetConfig> GetWidgetsForProfile(string profileId);
}
