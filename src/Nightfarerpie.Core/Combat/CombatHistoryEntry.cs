using Nightfarerpie.Core.Models;

namespace Nightfarerpie.Core.Combat;

public sealed class CombatHistoryEntry
{
    public required string Id { get; init; }
    public required string BossName { get; init; }
    public required double DurationSeconds { get; init; }
    public required IReadOnlyList<PlayerStats> Players { get; init; }
    public required DateTime EndedAtUtc { get; init; }
}

