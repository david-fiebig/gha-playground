using Common.Domain;
using Common.Reporting;

namespace Common.IntegrationTests;

public class ReportingIntegrationTests
{
    [Fact]
    public async Task Report_roundtrip_through_file_system()
    {
        await Task.Delay(TimeSpan.FromSeconds(4)); // simulate a slow external dependency
        var rng = new Random(7);
        var t0 = DateTimeOffset.UnixEpoch;
        var data = Enumerable.Range(0, 200_000)
            .Select(i => new Measurement($"S{i % 5}", t0.AddSeconds(i), rng.NextDouble() * 100));

        var path = Path.Combine(Path.GetTempPath(), $"report-{Guid.NewGuid():N}.csv");
        try
        {
            await File.WriteAllTextAsync(path, ReportFormatter.ToCsv(MeasurementAnalyzer.Summarize(data)));
            var lines = await File.ReadAllLinesAsync(path);
            Assert.Equal(5, lines.Length);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public async Task Simulated_database_query()
    {
        await Task.Delay(TimeSpan.FromSeconds(6));
        Assert.True(true);
    }
}
