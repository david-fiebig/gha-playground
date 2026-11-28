using Application1.Core;
using Platform.Mathematics;

namespace Application1.SlowTests;

/// <summary>Very slow tests (think: long-running end-to-end / soak tests).</summary>
public class TrajectorySlowTests
{
    [Fact]
    public void Range_matches_analytic_solution_at_high_resolution()
    {
        var calc = new TrajectoryCalculator();
        var v = new Vector2(30 * Math.Cos(Math.PI / 4), 30 * Math.Sin(Math.PI / 4));
        var range = calc.Range(v, 0.000005, maxSteps: int.MaxValue);
        var analytic = 30 * 30 / 9.81; // sin(2*45deg) == 1
        Assert.Equal(analytic, range, 1);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task Soak_test(int run)
    {
        await Task.Delay(TimeSpan.FromSeconds(20)); // simulate a long-running soak test
        Assert.True(run > 0);
    }
}
