namespace Platform.Mathematics;

public static class Numerics
{
    /// <summary>Composite Simpson integration of f over [a, b].</summary>
    public static double Integrate(Func<double, double> f, double a, double b, int intervals = 1_000)
    {
        if (intervals % 2 == 1) intervals++;
        var h = (b - a) / intervals;
        var sum = f(a) + f(b);
        for (var i = 1; i < intervals; i++)
            sum += f(a + i * h) * (i % 2 == 0 ? 2 : 4);
        return sum * h / 3;
    }

    /// <summary>Estimates PI with a Monte Carlo simulation (intentionally CPU heavy for large n).</summary>
    public static double EstimatePi(long samples, int seed = 42)
    {
        var rng = new Random(seed);
        long inside = 0;
        for (long i = 0; i < samples; i++)
        {
            double x = rng.NextDouble(), y = rng.NextDouble();
            if (x * x + y * y <= 1) inside++;
        }
        return 4.0 * inside / samples;
    }

    public static long Fibonacci(int n)
    {
        long a = 0, b = 1;
        for (var i = 0; i < n; i++) (a, b) = (b, a + b);
        return a;
    }
}
