using Common.Domain;
using Platform.Mathematics;

namespace Application1.Core;

/// <summary>Simulates a projectile and produces sensor-like measurements.</summary>
public sealed class TrajectoryCalculator(double gravity = 9.81)
{
    public IReadOnlyList<Vector2> Simulate(Vector2 velocity, double dt, int maxSteps = 100_000)
    {
        var points = new List<Vector2>();
        var pos = new Vector2(0, 0);
        for (var i = 0; i < maxSteps && pos.Y >= 0; i++)
        {
            points.Add(pos);
            pos += velocity * dt;
            velocity = velocity with { Y = velocity.Y - gravity * dt };
        }
        return points;
    }

    public IEnumerable<Measurement> ToMeasurements(IReadOnlyList<Vector2> points, DateTimeOffset start, double dt) =>
        points.Select((p, i) => new Measurement("height", start.AddSeconds(i * dt), p.Y));

    public double Range(Vector2 velocity, double dt, int maxSteps = 100_000) => Simulate(velocity, dt, maxSteps)[^1].X;

    public double MaxHeight(Vector2 velocity, double dt) => Simulate(velocity, dt).Max(p => p.Y);
}
