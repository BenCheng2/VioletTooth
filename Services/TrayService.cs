using System.Drawing;
using System.IO;
using System.Windows.Forms;
using VioletTooth.Localization;

namespace VioletTooth.Services;

public sealed class TrayService : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private bool _disposed;

    public event Action? OpenRequested;
    public event Action? ExitRequested;

    public TrayService()
    {
        _notifyIcon = new NotifyIcon
        {
            Icon = CreateIcon(),
            Text = Loc.T("AppName"),
            Visible = true
        };
        RebuildMenu();
        _notifyIcon.DoubleClick += (_, _) => OpenRequested?.Invoke();
        Loc.LanguageChanged += RebuildMenu;
    }

    public void ShowBalloon(string title, string text)
    {
        _notifyIcon.BalloonTipTitle = title;
        _notifyIcon.BalloonTipText = text;
        _notifyIcon.ShowBalloonTip(2500);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Loc.LanguageChanged -= RebuildMenu;
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }

    private void RebuildMenu()
    {
        _notifyIcon.Text = Loc.T("AppName");
        var menu = new ContextMenuStrip();
        menu.Items.Add(Loc.T("TrayOpen"), null, (_, _) => OpenRequested?.Invoke());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Loc.T("TrayExit"), null, (_, _) => ExitRequested?.Invoke());
        _notifyIcon.ContextMenuStrip = menu;
    }

    private static Icon CreateIcon()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "app.ico");
        if (File.Exists(path))
        {
            return new Icon(path);
        }

        var bitmap = new Bitmap(32, 32);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.Clear(Color.Transparent);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(Color.FromArgb(124, 58, 237));
            g.FillEllipse(brush, 2, 2, 28, 28);
            using var pen = new Pen(Color.White, 2.4f);
            g.DrawArc(pen, 8, 8, 16, 16, 210, 120);
            g.DrawArc(pen, 11, 11, 10, 10, 210, 120);
            g.FillEllipse(Brushes.White, 14, 14, 4, 4);
        }

        return Icon.FromHandle(bitmap.GetHicon());
    }
}
