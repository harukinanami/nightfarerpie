namespace Nightfarerpie.Core.Models;

public sealed class PlayerStats
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = "Tarnished";

    public double TotalDamage { get; init; }
    public double DamagePerSecond { get; init; }
    public double MaxHit { get; init; }

    public double DamageSharePercent { get; init; }
}

