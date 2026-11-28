using Application3.Geometry;
using Platform.Mathematics;

namespace Application3.UnitTests;

public class PolygonTests
{
    [Fact]
    public void Unit_square_area() =>
        Assert.Equal(1, new Polygon([new(0, 0), new(1, 0), new(1, 1), new(0, 1)]).Area(), 10);

    [Fact]
    public void Unit_square_perimeter() =>
        Assert.Equal(4, new Polygon([new(0, 0), new(1, 0), new(1, 1), new(0, 1)]).Perimeter(), 10);

    [Fact]
    public void Square_centroid() =>
        Assert.Equal(new Vector2(0.5, 0.5), new Polygon([new(0, 0), new(1, 0), new(1, 1), new(0, 1)]).Centroid());
}
