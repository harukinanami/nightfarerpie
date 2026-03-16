using Nightfarerpie.Core.Models;

namespace Nightfarerpie.Core.State;

public sealed class AppState
{
    public CombatSnapshot CurrentSnapshot { get; private set; } = new();

    public void Update(CombatSnapshot snapshot)
    {
        CurrentSnapshot = snapshot;
    }
}

