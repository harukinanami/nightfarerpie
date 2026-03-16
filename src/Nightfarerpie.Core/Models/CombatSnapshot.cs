using System;
using System.Collections.Generic;

namespace Nightfarerpie.Core.Models;

public sealed class CombatSnapshot
{
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    public IReadOnlyList<PlayerStats> Players { get; init; } = Array.Empty<PlayerStats>();

    public BossState? Boss { get; init; }

    /// <summary>
    /// 当前战斗持续时间（秒）。
    /// </summary>
    public double ElapsedSeconds { get; init; }
}

