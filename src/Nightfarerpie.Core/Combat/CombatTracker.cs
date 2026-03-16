using Nightfarerpie.Core.Models;

namespace Nightfarerpie.Core.Combat;

public sealed class CombatTracker
{
    private bool _wasAlive = true;
    private DateTime _lastNonZeroBossTime = DateTime.UtcNow;

    /// <summary>
    /// 当检测到战斗结束时触发。
    /// </summary>
    public event Action<CombatHistoryEntry>? CombatEnded;

    /// <summary>
    /// 调用以更新当前快照并检查是否需要发出战斗结束事件。
    /// </summary>
    public void Update(CombatSnapshot snapshot)
    {
        var bossHealth = snapshot.Boss?.HealthPercent ?? 0;

        if (bossHealth > 0)
        {
            _wasAlive = true;
            _lastNonZeroBossTime = DateTime.UtcNow;
            return;
        }

        // Boss 已经死亡
        if (_wasAlive)
        {
            _wasAlive = false;
            _lastNonZeroBossTime = DateTime.UtcNow;
            return;
        }

        // Boss 已死亡并维持一段时间后，宣布战斗结束
        var elapsedSinceDead = (DateTime.UtcNow - _lastNonZeroBossTime).TotalSeconds;
        if (elapsedSinceDead >= 3) // 3 秒缓冲
        {
            _wasAlive = true; // 重置

            if (snapshot.Boss is not null)
            {
                var entry = new CombatHistoryEntry
                {
                    Id = Guid.NewGuid().ToString("N"),
                    BossName = snapshot.Boss.Name,
                    DurationSeconds = snapshot.ElapsedSeconds,
                    Players = snapshot.Players,
                    EndedAtUtc = DateTime.UtcNow
                };

                CombatEnded?.Invoke(entry);
            }
        }
    }
}

