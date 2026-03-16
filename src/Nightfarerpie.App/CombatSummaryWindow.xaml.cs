using System.Linq;
using System.Windows;
using Nightfarerpie.Core.Combat;

namespace Nightfarerpie.App;

public partial class CombatSummaryWindow : Window
{
    public CombatSummaryWindow(CombatHistoryEntry entry)
    {
        InitializeComponent();

        BossNameText.Text = entry.BossName;
        DurationText.Text = $"Duration {entry.DurationSeconds:F1}s - {entry.EndedAtUtc.ToLocalTime()}";

        var orderedPlayers = entry.Players
            .OrderByDescending(p => p.TotalDamage)
            .ToList();

        PlayersList.ItemsSource = orderedPlayers;
    }
}

