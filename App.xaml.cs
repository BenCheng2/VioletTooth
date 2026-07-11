using System.Windows;
using VioletTooth.Localization;
using VioletTooth.Services;

namespace VioletTooth;

public partial class App : System.Windows.Application
{
    private Mutex? _mutex;
    private bool _ownsMutex;
    private TrayService? _tray;
    private ConnectionHistoryStore? _history;
    private ConnectionMonitor? _monitor;
    private KickSettingsStore? _kickSettings;
    private AutoKickService? _autoKick;
    private MainWindow? _mainWindow;
    private bool _exitRequested;

    public static ConnectionHistoryStore History =>
        ((App)Current)._history ?? throw new InvalidOperationException("App not initialized");

    public static ConnectionMonitor Monitor =>
        ((App)Current)._monitor ?? throw new InvalidOperationException("App not initialized");

    public static KickSettingsStore KickSettings =>
        ((App)Current)._kickSettings ?? throw new InvalidOperationException("App not initialized");

    public static AutoKickService AutoKick =>
        ((App)Current)._autoKick ?? throw new InvalidOperationException("App not initialized");

    public static TrayService Tray =>
        ((App)Current)._tray ?? throw new InvalidOperationException("App not initialized");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        Loc.Initialize();

        _mutex = new Mutex(true, @"Local\VioletTooth.SingleInstance", out var createdNew);
        _ownsMutex = createdNew;
        if (!createdNew)
        {
            System.Windows.MessageBox.Show(Loc.T("AlreadyRunning"), Loc.T("AppName"));
            Shutdown();
            return;
        }

        _history = new ConnectionHistoryStore();
        _monitor = new ConnectionMonitor(_history);
        _monitor.Start();

        _tray = new TrayService();
        _tray.OpenRequested += ShowMainWindow;
        _tray.ExitRequested += ExitApp;

        _kickSettings = new KickSettingsStore();
        _autoKick = new AutoKickService(_history, _monitor, _kickSettings);
        _autoKick.StatusChanged += text =>
            Dispatcher.Invoke(() => _tray?.ShowBalloon(Loc.T("AppName"), text));
        _autoKick.Start();

        var startMinimized = e.Args.Any(a =>
            string.Equals(a, "--minimized", StringComparison.OrdinalIgnoreCase));

        _mainWindow = new MainWindow();
        _mainWindow.Closing += MainWindow_Closing;

        _mainWindow.ShowInTaskbar = !startMinimized;
        _mainWindow.Show();
        if (startMinimized)
        {
            _mainWindow.Hide();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _autoKick?.Dispose();
        _monitor?.Dispose();
        _tray?.Dispose();

        if (_ownsMutex)
        {
            try
            {
                _mutex?.ReleaseMutex();
            }
            catch
            {
                // Ignore shutdown races.
            }
        }

        _mutex?.Dispose();
        base.OnExit(e);
    }

    private void ShowMainWindow()
    {
        if (_mainWindow is null)
        {
            return;
        }

        _mainWindow.ShowInTaskbar = true;
        if (!_mainWindow.IsVisible)
        {
            _mainWindow.Show();
        }

        if (_mainWindow.WindowState == WindowState.Minimized)
        {
            _mainWindow.WindowState = WindowState.Normal;
        }

        _mainWindow.Activate();
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_exitRequested)
        {
            return;
        }

        e.Cancel = true;
        _mainWindow?.Hide();
        _tray?.ShowBalloon(Loc.T("AppName"), Loc.T("TrayStillRunning"));
    }

    private void ExitApp()
    {
        _exitRequested = true;
        Shutdown();
    }
}
