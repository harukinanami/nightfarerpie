using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Nightfarerpie.Core.Models;
using Nightfarerpie.Core.State;
using Nightfarerpie.Core.Combat;
using Nightfarerpie.Data;
using Nightfarerpie.Data.Mock;
using Nightfarerpie.Infrastructure;

namespace Nightfarerpie.App;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly AppState _state;

    public MainViewModel(AppState state)
    {
        _state = state;
    }

    public CombatSnapshot CurrentSnapshot
    {
        get => _state.CurrentSnapshot;
        set
        {
            if (!ReferenceEquals(_state.CurrentSnapshot, value))
            {
                _state.Update(value);
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void NotifySnapshotChanged()
    {
        OnPropertyChanged(nameof(CurrentSnapshot));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public partial class MainWindow : Window
{
    private readonly IGameDataSource _dataSource;
    private readonly MainViewModel _viewModel;
    private readonly CancellationTokenSource _cts = new();
    private readonly CombatTracker _combatTracker = new();
    private readonly CombatHistoryStore _historyStore;

    public MainWindow()
    {
        InitializeComponent();

        var state = new AppState();
        var appDataDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var historyPath = Path.Combine(appDataDir, "nightfarerpie", "history.json");
        _historyStore = new CombatHistoryStore(historyPath);

        _dataSource = new MockGameDataSource();
        _viewModel = new MainViewModel(state)
        {
            CurrentSnapshot = _dataSource.PollSnapshot()
        };

        DataContext = _viewModel;

        _combatTracker.CombatEnded += OnCombatEnded;

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnSettingsClicked(object sender, RoutedEventArgs e)
    {
        var settingsWindow = new SettingsWindow(Opacity)
        {
            Owner = this
        };

        if (settingsWindow.ShowDialog() == true)
        {
            Opacity = settingsWindow.OverlayOpacity;
        }
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _ = RunPollingLoopAsync(_cts.Token);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _cts.Cancel();
    }

    private async Task RunPollingLoopAsync(CancellationToken cancellationToken)
    {
        var interval = TimeSpan.FromMilliseconds(200); // 5 FPS 预览

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var snapshot = _dataSource.PollSnapshot();

                _combatTracker.Update(snapshot);

                await Dispatcher.InvokeAsync(() =>
                {
                    _viewModel.CurrentSnapshot = snapshot;
                    _viewModel.NotifySnapshotChanged();
                });

                await Task.Delay(interval, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // ignore
        }
    }

    private void OnCombatEnded(CombatHistoryEntry entry)
    {
        _historyStore.Append(entry);

        Dispatcher.Invoke(() =>
        {
            var summary = new CombatSummaryWindow(entry)
            {
                Owner = this
            };
            summary.Show();
        });
    }
}

