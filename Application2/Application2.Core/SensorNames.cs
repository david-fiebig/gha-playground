namespace Application2.Core;

public static class SensorNames
{
    public static IReadOnlyList<string> Parse(string csv) =>
        csv.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries).Distinct().ToList();
}
