using Platform.Mathematics;

namespace Common.Domain;

public sealed record Measurement(string Sensor, DateTimeOffset Timestamp, double Value);

public sealed record MeasurementSummary(string Sensor, int Count, double Mean, double Median, double StdDev);

public static class MeasurementAnalyzer
{
    public static IReadOnlyList<MeasurementSummary> Summarize(IEnumerable<Measurement> measurements) =>
        measurements
            .GroupBy(m => m.Sensor)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var values = g.Select(m => m.Value).ToArray();
                return new MeasurementSummary(g.Key, values.Length, Statistics.Mean(values),
                    Statistics.Median(values), Statistics.StandardDeviation(values));
            })
            .ToList();
}
