using Common.Domain;

namespace Application2.Core;

public sealed class SensorSimulator(int seed)
{
    private readonly Random _rng = new(seed);

    public IEnumerable<Measurement> Generate(IReadOnlyList<string> sensors, int count, DateTimeOffset start)
    {
        for (var i = 0; i < count; i++)
            foreach (var s in sensors)
                yield return new Measurement(s, start.AddMinutes(i), 20 + _rng.NextDouble() * 5);
    }
}
