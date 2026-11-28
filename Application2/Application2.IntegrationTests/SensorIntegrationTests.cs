using Application2.Core;
using Common.Domain;

namespace Application2.IntegrationTests;

public class SensorIntegrationTests
{
    [Fact]
    public async Task Large_simulation_summarizes_correctly()
    {
        await Task.Delay(TimeSpan.FromSeconds(5)); // simulated message broker
        var data = new SensorSimulator(3).Generate(["a", "b", "c"], 300_000, DateTimeOffset.UnixEpoch);
        var summary = MeasurementAnalyzer.Summarize(data);
        Assert.All(summary, s => Assert.Equal(22.5, s.Mean, 1));
    }
}
