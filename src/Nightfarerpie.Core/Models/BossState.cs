namespace Nightfarerpie.Core.Models;

public sealed class BossState
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = "Boss";

    /// <summary>
    /// 当前血量百分比 0-100。
    /// </summary>
    public double HealthPercent { get; init; }

    /// <summary>
    /// 当前阶段（如 P1/P2）。
    /// </summary>
    public int Phase { get; init; } = 1;

    /// <summary>
    /// 估算剩余时间（秒），基于当前 DPS。
    /// </summary>
    public double? EstimatedTimeRemainingSeconds { get; init; }
}

