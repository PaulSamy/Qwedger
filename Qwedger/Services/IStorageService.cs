using System.Collections.Generic;
using System.Threading.Tasks;

namespace Qwedger.Services;

public interface IStorageService
{
    Task SaveAsync<T>(string fileName, T data, string subFolder = "Config");
    Task<T?> LoadAsync<T>(string fileName, string subFolder = "Config");
    void Delete(string fileName, string subFolder = "Config");
    List<string> ListFiles(string subFolder = "Config", string pattern = "*.json");
}
