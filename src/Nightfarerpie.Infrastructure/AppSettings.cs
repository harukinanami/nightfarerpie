namespace Nightfarerpie.Infrastructure;

public sealed class AppSettings
{
    public double WindowLeft { get; set; } = 100;
    public double WindowTop { get; set; } = 100;
    public double WindowWidth { get; set; } = 520;
    public double WindowHeight { get; set; } = 180;

    /// <summary>
    /// 主叠加窗口刷新间隔（毫秒）。
    /// </summary>
    public int RefreshIntervalMilliseconds { get; set; } = 200;

    public double Opacity { get; set; } = 0.9;
}

