using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Qwedger.Services;

public class FileStorageService : IStorageService
{
    private readonly string _appDataPath;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly ILogger<FileStorageService> _logger;

    public FileStorageService(ILogger<FileStorageService> logger)
    {
        _appDataPath = AppPaths.GetActiveStoragePath();
        
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        _logger = logger;
        EnsureDirectoriesExist();
    }

    private void EnsureDirectoriesExist()
    {
        var directories = new[]
        {
            _appDataPath,
            Path.Combine(_appDataPath, "Config"),
            Path.Combine(_appDataPath, "Data"),
            Path.Combine(_appDataPath, "Themes"),
            Path.Combine(_appDataPath, "Widgets"),
            Path.Combine(_appDataPath, "Plugins"),
            Path.Combine(_appDataPath, "Logs")
        };

        foreach (var dir in directories)
        {
            Directory.CreateDirectory(dir);
        }
    }

    public async Task SaveAsync<T>(string fileName, T data, string subFolder = "Config")
    {
        try
        {
            var path = GetFullPath(fileName, subFolder);
            var json = JsonSerializer.Serialize(data, _jsonOptions);
            await File.WriteAllTextAsync(path, json);
            _logger.LogDebug($"Saved {fileName} to {subFolder}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to save {fileName}");
            throw;
        }
    }

    public async Task<T?> LoadAsync<T>(string fileName, string subFolder = "Config")
    {
        try
        {
            var path = GetFullPath(fileName, subFolder);
            
            if (!File.Exists(path))
            {
                _logger.LogWarning($"File not found: {fileName}");
                return default;
            }

            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<T>(json, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to load {fileName}");
            return default;
        }
    }

    public void Delete(string fileName, string subFolder = "Config")
    {
        var path = GetFullPath(fileName, subFolder);
        if (File.Exists(path))
        {
            File.Delete(path);
            _logger.LogDebug($"Deleted {fileName}");
        }
    }

    public List<string> ListFiles(string subFolder = "Config", string pattern = "*.json")
    {
        var dir = Path.Combine(_appDataPath, subFolder);
        if (!Directory.Exists(dir)) return new List<string>();
        return Directory.GetFiles(dir, pattern).Select(Path.GetFileName).ToList()!;
    }

    private string GetFullPath(string fileName, string subFolder)
    {
        var folder = Path.Combine(_appDataPath, subFolder);
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, fileName);
    }
}
