using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Threading;
using Qwedger.Models;

namespace Qwedger.ViewModels;

public class WidgetViewModel : INotifyPropertyChanged
{
    private AppSettings _appSettings = new AppSettings();
    
    public AppSettings GlobalSettings // keep name so XAML bindings don't break
    {
        get => _appSettings;
        set { _appSettings = value; OnPropertyChanged(); }
    }

    public ObservableCollection<WidgetItemViewModel> Widgets { get; } = new ObservableCollection<WidgetItemViewModel>();

    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
