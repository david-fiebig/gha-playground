namespace Platform.Mathematics;

public readonly record struct Vector2(double X, double Y)
{
    public double Length => Math.Sqrt(X * X + Y * Y);
    public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector2 operator *(Vector2 a, double s) => new(a.X * s, a.Y * s);
    public double Dot(Vector2 other) => X * other.X + Y * other.Y;
}
