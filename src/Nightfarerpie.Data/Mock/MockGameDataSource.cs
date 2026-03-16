using Nightfarerpie.Core.Models;

namespace Nightfarerpie.Data.Mock;

public sealed class MockGameDataSource : IGameDataSource
{
    private readonly DateTime _startTime = DateTime.UtcNow;

    public CombatSnapshot PollSnapshot()
    {
        var elapsed = (DateTime.UtcNow - _startTime).TotalSeconds;

        // 模拟 Boss 血量线性下降
        var bossHealth = Math.Max(0, 100 - elapsed * 2); // 每秒掉 2%
        var phase = bossHealth > 50 ? 1 : 2;

        // 模拟两名玩家伤害
        var totalDuration = Math.Max(1, elapsed);
        var p1Damage = elapsed * 800; // 假设平均 800 DPS
        var p2Damage = elapsed * 650;

        var totalDamage = p1Damage + p2Damage;

        var boss = new BossState
        {
            Id = "mock-boss",
            Name = "Mock Encounter",
            HealthPercent = bossHealth,
            Phase = phase,
            EstimatedTimeRemainingSeconds = bossHealth > 0
                ? bossHealth / 2.0 // 与每秒 2% 的掉血速率匹配
                : null
        };

        var players = new[]
        {
            new PlayerStats
            {
                Id = "p1",
                Name = "Tarnished A",
                TotalDamage = p1Damage,
                DamagePerSecond = p1Damage / totalDuration,
                MaxHit = 3200,
                DamageSharePercent = totalDamage > 0 ? p1Damage / totalDamage * 100 : 0
            },
            new PlayerStats
            {
                Id = "p2",
                Name = "Tarnished B",
                TotalDamage = p2Damage,
                DamagePerSecond = p2Damage / totalDuration,
                MaxHit = 2800,
                DamageSharePercent = totalDamage > 0 ? p2Damage / totalDamage * 100 : 0
            }
        };

        return new CombatSnapshot
        {
            Timestamp = DateTime.UtcNow,
            ElapsedSeconds = elapsed,
            Boss = boss,
            Players = players
        };
    }
}

