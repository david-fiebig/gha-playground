using Platform.Core;
using Platform.Mathematics;

namespace Platform.UnitTests;

public class MathematicsTests
{
    [Fact]
    public void Vector_length_is_euclidean() => Assert.Equal(5, new Vector2(3, 4).Length, 10);

    [Fact]
    public void Vector_addition() => Assert.Equal(new Vector2(4, 6), new Vector2(1, 2) + new Vector2(3, 4));

    [Theory]
    [InlineData(new[] { 1.0, 2, 3, 4 }, 2.5)]
    [InlineData(new[] { 5.0 }, 5)]
    public void Mean_is_computed(double[] values, double expected) => Assert.Equal(expected, Statistics.Mean(values), 10);

    [Fact]
    public void Median_of_even_count() => Assert.Equal(2.5, Statistics.Median([4, 1, 3, 2]), 10);

    [Fact]
    public void Simpson_integrates_x_squared() => Assert.Equal(9, Numerics.Integrate(x => x * x, 0, 3), 6);

    [Fact]
    public void Fibonacci_10() => Assert.Equal(55, Numerics.Fibonacci(10));

    [Fact]
    public void Guard_rejects_negative() => Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Positive(-1, "x"));

    [Fact]
    public void Result_matches() => Assert.Equal("ok:1", Result<int>.Ok(1).Match(v => $"ok:{v}", e => e));

    [Fact]
    public void Variance_of_constant_is_zero() => Assert.Equal(0, Statistics.Variance([3, 3, 3]), 10);

    [Fact]
    public void Variance_is_squared_std_dev() => Assert.Equal(1.25, Statistics.Variance([1, 2, 3, 4]), 10);
}
