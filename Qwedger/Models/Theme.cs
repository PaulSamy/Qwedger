using System.Collections.Generic;

namespace Qwedger.Models;

public class Theme
{
    public string Id { get; set; } = "dark";
    public string Name { get; set; } = "Dark";
    public bool IsDark { get; set; } = true;
    public Dictionary<string, string> Colors { get; set; } = new();
    public Dictionary<string, object> Styles { get; set; } = new();
}
