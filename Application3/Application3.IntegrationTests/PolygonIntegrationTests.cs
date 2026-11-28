using Application3.Geometry;

namespace Application3.IntegrationTests;

public class PolygonIntegrationTests
{
    [Fact]
    public async Task Regular_polygon_converges_to_circle()
    {
        await Task.Delay(TimeSpan.FromSeconds(3)); // simulated CAD service
        var polygon = Polygon.Regular(5_000_000, 1);
        Assert.Equal(Math.PI, polygon.Area(), 6);
        Assert.Equal(2 * Math.PI, polygon.Perimeter(), 6);
    }
}
