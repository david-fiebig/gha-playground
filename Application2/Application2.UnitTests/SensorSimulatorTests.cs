using Application2.Core;

namespace Application2.UnitTests;

public class SensorSimulatorTests
{
    [Fact]
    public void Generates_count_per_sensor() =>
        Assert.Equal(20, new SensorSimulator(1).Generate(["a", "b"], 10, DateTimeOffset.UnixEpoch).Count());

    [Fact]
    public void Values_in_range() =>
        Assert.All(new SensorSimulator(1).Generate(["a"], 100, DateTimeOffset.UnixEpoch),
            m => Assert.InRange(m.Value, 20, 25));
}
