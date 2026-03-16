using System;
using System.IO;
using System.Windows;
using Nightfarerpie.Infrastructure;

namespace Nightfarerpie.App;

public partial class App : Application
{
    private AppSettings? _settings;
    private AppSettingsStore? _store;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "nightfarerpie");
        var configPath = Path.Combine(configDir, "config.json");

        _store = new AppSettingsStore(configPath);
        _settings = _store.Load();

        MainWindow = new MainWindow();
        ApplyWindowSettings(MainWindow, _settings);
        MainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_settings is not null && MainWindow is not null && _store is not null)
        {
            _settings.WindowLeft = MainWindow.Left;
            _settings.WindowTop = MainWindow.Top;
            _settings.WindowWidth = MainWindow.Width;
            _settings.WindowHeight = MainWindow.Height;
            _settings.Opacity = MainWindow.Opacity;

            _store.Save(_settings);
        }

        base.OnExit(e);
    }

    private static void ApplyWindowSettings(Window window, AppSettings settings)
    {
        window.Left = settings.WindowLeft;
        window.Top = settings.WindowTop;
        window.Width = settings.WindowWidth;
        window.Height = settings.WindowHeight;
        window.Opacity = settings.Opacity;
    }
}

