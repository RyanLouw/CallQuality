namespace CallQuality.Models;

public sealed record MyStatsViewModel(MyStatsTotals? Today, MyStatsTotals? ThisMonth);

public sealed record MyStatsTotals(decimal TotalCompleted, decimal TotalTarget)
{
    public decimal? Percentage => TotalTarget > 0
        ? TotalCompleted / TotalTarget * 100m
        : null;

    public decimal RingFill => Math.Clamp(Percentage ?? 0m, 0m, 100m);
}
