using System;
using System.Collections.Generic;

namespace Qwedger.Models;

public class WidgetProfile
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "Default Profile";
    public string Description { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public List<string> WidgetIds { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime ModifiedAt { get; set; } = DateTime.Now;
}
