namespace Platform.Core;

public static class Guard
{
    public static T NotNull<T>(T? value, string name) where T : class
        => value ?? throw new ArgumentNullException(name);

    public static double Positive(double value, string name)
        => value > 0 ? value : throw new ArgumentOutOfRangeException(name, value, "Value must be positive.");

    public static int InRange(int value, int min, int max, string name)
        => value >= min && value <= max
            ? value
            : throw new ArgumentOutOfRangeException(name, value, $"Value must be in [{min}, {max}].");
}
