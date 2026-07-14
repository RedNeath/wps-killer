using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using WPSKiller.Commands;
using WPSKiller.Threading;

namespace WPSKiller;

public partial class App : Application
{
    private TrayIcon _trayIcon;
    private KillerThread _killerThread = new KillerThread();

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Do not show a main window
            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            desktop.MainWindow = null;

            // Initialize tray icon
            InitializeTrayIcon();
        }
        base.OnFrameworkInitializationCompleted();
    }

    private void InitializeTrayIcon()
    {
        _trayIcon = new TrayIcon
        {
            Icon = new WindowIcon(new Bitmap(AssetLoader.Open(new Uri("avares://WPSKiller/Assets/avalonia-logo.ico")))),
            ToolTipText = "WPS Killer"
        };

        var menu = new NativeMenu
        {
            new NativeMenuItem("Start") { 
                Command = new StartKillerCommand(),
                CommandParameter = new CommandParameter { KillerThread = _killerThread }
            },
            new NativeMenuItem("Stop") { 
                Command = new StopKillerCommand(),
                CommandParameter = new CommandParameter { KillerThread = _killerThread }
            },
            new NativeMenuItemSeparator(),
            new NativeMenuItem("Exit") { 
                Command = new ExitCommand(_trayIcon),
                CommandParameter = new CommandParameter { KillerThread = _killerThread }
            },
        };

        _trayIcon.Menu = menu;
        TrayIcon.SetIcons(this, new TrayIcons { _trayIcon });
    }
}