using Nightfarerpie.Core.Models;

namespace Nightfarerpie.Data;

public interface IGameDataSource
{
    /// <summary>
    /// 轮询一次游戏状态，返回当前战斗快照。
    /// 实现应尽量无阻塞，以便高频调用。
    /// </summary>
    CombatSnapshot PollSnapshot();
}

