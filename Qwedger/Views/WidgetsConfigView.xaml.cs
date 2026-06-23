using System.Windows;
using System.Windows.Controls;
using Qwedger.Models;
using Qwedger.ViewModels;

namespace Qwedger.Views;

public partial class WidgetsConfigView : System.Windows.Controls.UserControl
{
    public WidgetsConfigView()
    {
        InitializeComponent();
    }

    private void AddHardware_Click(object sender, RoutedEventArgs e)
    {
        if (this.DataContext is WidgetsConfigViewModel vm)
        {
            vm.Parent.Widgets.Add(new WidgetConfig { Type = "HardwareMonitor", Sensor = "CPU" });
        }
    }

    private void AddPing_Click(object sender, RoutedEventArgs e)
    {
        if (this.DataContext is WidgetsConfigViewModel vm)
        {
            vm.Parent.Widgets.Add(new WidgetConfig { Type = "PingMonitor", Name = "New Server", Url = "1.1.1.1" });
        }
    }

}
