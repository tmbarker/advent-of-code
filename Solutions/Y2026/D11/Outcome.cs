using Interval = Utilities.Numerics.Range<long>;

namespace Solutions.Y2026.D11;

public sealed record Outcome(IDictionary<Interval, long> SeedCounts)
{
    public long Acc
    {
        get
        {
            var interval = SeedCounts.Keys.Single();
            if (interval.Length != 1)
            {
                throw new NoSolutionException($"Outcome is not a single value: {interval}");
            }

            return interval.Min;
        }
    }

    public long CountSeedsReaching(long acc)
    {
        var total = 0L;

        foreach (var (interval, count) in SeedCounts)
        {
            if (interval.Contains(acc))
            {
                total += count;
            }
        }

        return total;
    }
}
