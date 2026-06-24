using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Qwedger.ViewModels;

namespace Qwedger;

public partial class WidgetWindow : Window
{
    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int WS_EX_TOOLWINDOW = 0x00000080;
    private const int GWL_EXSTYLE = (-20);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hwnd, int index);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    public WidgetWindow()
    {
        InitializeComponent();
        Loaded += WidgetWindow_Loaded;
        Closed += WidgetWindow_Closed;
    }

    private void WidgetWindow_Loaded(object sender, RoutedEventArgs e)
    {
        var vm = (WidgetViewModel)DataContext;
        Qwedger.Helpers.WindowBlur.EnableBlur(this, vm.GlobalSettings.EnableWidgetBackground);
        
        vm.PropertyChanged += (s, ev) =>
        {
            if (ev.PropertyName == nameof(vm.GlobalSettings))
            {
                Qwedger.Helpers.WindowBlur.EnableBlur(this, vm.GlobalSettings.EnableWidgetBackground);
            }
        };
    }

    private void WidgetWindow_Closed(object? sender, EventArgs e)
    {
    }

    [DllImport("gdi32.dll")]
    private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

    [DllImport("user32.dll")]
    private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

    private void UpdateRegion()
    {
        var helper = new WindowInteropHelper(this);
        if (helper.Handle != IntPtr.Zero && this.ActualWidth > 0 && this.ActualHeight > 0)
        {
            var dpi = System.Windows.Media.VisualTreeHelper.GetDpi(this);
            int w = (int)(this.ActualWidth * dpi.DpiScaleX);
            int h = (int)(this.ActualHeight * dpi.DpiScaleY);
            int r = (int)(24 * dpi.DpiScaleX); // CornerRadius=12 -> diameter=24

            IntPtr hrgn = CreateRoundRectRgn(0, 0, w, h, r, r);
            SetWindowRgn(helper.Handle, hrgn, true);
        }
    }

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateRegion();
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        
        var helper = new WindowInteropHelper(this);
        var hwnd = helper.Handle;
        
        // Make click-through and remove from Alt-Tab/Win+D logic
        int extendedStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
        SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW);

        // Setting the Owner to Progman keeps it attached to the desktop z-order
        // without embedding it as a child (which breaks with Lively Wallpaper)
        IntPtr progman = FindWindow("Progman", null);
        if (progman != IntPtr.Zero)
        {
            helper.Owner = progman;
        }
    }

    public void ApplyPositioning()
    {
        var vm = DataContext as ViewModels.WidgetViewModel;
        if (vm == null) return;
        
        var settings = vm.GlobalSettings;
        var hwnd = new WindowInteropHelper(this).Handle;
        var screen = System.Windows.Forms.Screen.FromHandle(hwnd);
        if (screen == null) return;

        double left = 0;
        double top = 0;

        switch (settings.Position)
        {
            case "TopLeft":
                left = screen.WorkingArea.Left;
                top = screen.WorkingArea.Top;
                break;
            case "TopRight":
                left = screen.WorkingArea.Right - this.ActualWidth;
                top = screen.WorkingArea.Top;
                break;
            case "BottomLeft":
                left = screen.WorkingArea.Left;
                top = screen.WorkingArea.Bottom - this.ActualHeight;
                break;
            case "BottomRight":
                left = screen.WorkingArea.Right - this.ActualWidth;
                top = screen.WorkingArea.Bottom - this.ActualHeight;
                break;
            default:
                left = screen.WorkingArea.Right - this.ActualWidth;
                top = screen.WorkingArea.Top;
                break;
        }

        this.Left = left + settings.OffsetX;
        this.Top = top + settings.OffsetY;
    }
}