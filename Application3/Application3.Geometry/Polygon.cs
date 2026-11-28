using Platform.Mathematics;

namespace Application3.Geometry;

public sealed class Polygon(IReadOnlyList<Vector2> vertices)
{
    public IReadOnlyList<Vector2> Vertices { get; } = vertices;

    /// <summary>Shoelace formula.</summary>
    public double Area()
    {
        double sum = 0;
        for (var i = 0; i < Vertices.Count; i++)
        {
            var a = Vertices[i];
            var b = Vertices[(i + 1) % Vertices.Count];
            sum += a.X * b.Y - b.X * a.Y;
        }
        return Math.Abs(sum) / 2;
    }

    public double Perimeter() =>
        Vertices.Select((v, i) => (Vertices[(i + 1) % Vertices.Count] - v).Length).Sum();

    public Vector2 Centroid() =>
        new(Vertices.Average(v => v.X), Vertices.Average(v => v.Y));

    public static Polygon Regular(int sides, double radius) =>
        new(Enumerable.Range(0, sides)
            .Select(i => new Vector2(radius * Math.Cos(2 * Math.PI * i / sides), radius * Math.Sin(2 * Math.PI * i / sides)))
            .ToList());
}
