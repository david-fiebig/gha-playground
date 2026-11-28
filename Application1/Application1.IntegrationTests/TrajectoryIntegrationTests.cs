using Application1.Core;
using Common.Domain;
using Platform.Mathematics;

namespace Application1.IntegrationTests;

public class TrajectoryIntegrationTests
{
    [Fact]
    public async Task Simulation_feeds_measurement_pipeline()
    {
        await Task.Delay(TimeSpan.FromSeconds(5)); // simulated device warm-up
        var calc = new TrajectoryCalculator();
        var points = calc.Simulate(new Vector2(20, 20), 0.0001);
        var summary = MeasurementAnalyzer.Summarize(calc.ToMeasurements(points, DateTimeOffset.UnixEpoch, 0.0001));
        Assert.Single(summary);
        Assert.True(summary[0].Mean > 0);
    }
}
