using System;
using System.IO;

namespace Qwedger.Services;

public static class AppPaths
{
    public static string GetAppDataPath()
    {
        // Option 1: User AppData (default, per-user)
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Qwedger"
        );
    }

    // Option 2: Portable mode (move with the app)
    public static string GetPortablePath()
    {
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
    }

    // Check if running in portable mode
    public static bool IsPortableMode()
    {
        var portableFlag = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "portable.txt");
        return File.Exists(portableFlag);
    }
    
    public static string GetActiveStoragePath()
    {
        return IsPortableMode() ? GetPortablePath() : GetAppDataPath();
    }
}
