using Platform.Core;

namespace Platform.Mathematics;

public static class Statistics
{
    public static double Mean(IReadOnlyCollection<double> values)
    {
        Guard.NotNull(values, nameof(values));
        if (values.Count == 0) throw new ArgumentException("Sequence is empty.", nameof(values));
        return values.Sum() / values.Count;
    }

    public static double StandardDeviation(IReadOnlyCollection<double> values)
    {
        var mean = Mean(values);
        return Math.Sqrt(values.Sum(v => (v - mean) * (v - mean)) / values.Count);
    }

    public static double Median(IReadOnlyCollection<double> values)
    {
        var sorted = values.Order().ToArray();
        if (sorted.Length == 0) throw new ArgumentException("Sequence is empty.", nameof(values));
        var mid = sorted.Length / 2;
        return sorted.Length % 2 == 0 ? (sorted[mid - 1] + sorted[mid]) / 2 : sorted[mid];
    }

    public static double Variance(IReadOnlyCollection<double> values)
    {
        var sd = StandardDeviation(values);
        return sd * sd;
    }
}
