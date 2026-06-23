using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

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
                left = screen.WorkingArea.Right - this.Width;
                top = screen.WorkingArea.Top;
                break;
            case "BottomLeft":
                left = screen.WorkingArea.Left;
                top = screen.WorkingArea.Bottom - this.Height;
                break;
            case "BottomRight":
                left = screen.WorkingArea.Right - this.Width;
                top = screen.WorkingArea.Bottom - this.Height;
                break;
            default:
                left = screen.WorkingArea.Right - this.Width;
                top = screen.WorkingArea.Top;
                break;
        }

        this.Left = left + settings.OffsetX;
        this.Top = top + settings.OffsetY;
    }
}