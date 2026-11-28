using Platform.Mathematics;

namespace Platform.IntegrationTests;

/// <summary>Slow tests: heavy computation plus simulated I/O latency.</summary>
public class NumericsIntegrationTests
{
    [Fact]
    public void Monte_carlo_pi_converges()
    {
        var pi = Numerics.EstimatePi(30_000_000);
        Assert.Equal(Math.PI, pi, 2);
    }

    [Fact]
    public async Task Statistics_over_simulated_dataset()
    {
        await Task.Delay(TimeSpan.FromSeconds(5)); // simulate loading a dataset from a remote store
        var rng = new Random(1);
        var data = Enumerable.Range(0, 1_000_000).Select(_ => rng.NextDouble()).ToArray();
        Assert.Equal(0.5, Statistics.Mean(data), 2);
        Assert.Equal(Math.Sqrt(1.0 / 12), Statistics.StandardDeviation(data), 2);
    }

    [Fact]
    public void High_resolution_integration_of_sine()
    {
        var result = Numerics.Integrate(Math.Sin, 0, Math.PI, 50_000_000);
        Assert.Equal(2, result, 8);
    }
}
