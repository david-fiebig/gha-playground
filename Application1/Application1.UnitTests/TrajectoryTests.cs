using Application1.Core;
using Platform.Mathematics;

namespace Application1.UnitTests;

public class TrajectoryTests
{
    [Fact]
    public void Trajectory_starts_at_origin() =>
        Assert.Equal(new Vector2(0, 0), new TrajectoryCalculator().Simulate(new Vector2(1, 1), 0.1)[0]);

    [Fact]
    public void Range_is_positive() => Assert.True(new TrajectoryCalculator().Range(new Vector2(10, 10), 0.01) > 0);

    [Fact]
    public void No_gravity_stops_at_max_steps() =>
        Assert.Equal(50, new TrajectoryCalculator(0).Simulate(new Vector2(1, 1), 0.1, maxSteps: 50).Count);

    [Fact]
    public void Max_height_is_close_to_analytic() =>
        Assert.Equal(10 * 10 / (2 * 9.81), new TrajectoryCalculator().MaxHeight(new Vector2(1, 10), 0.0001), 2);
}
