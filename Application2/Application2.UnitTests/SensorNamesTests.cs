using Application2.Core;

namespace Application2.UnitTests;

public class SensorNamesTests
{
    [Fact]
    public void Parse_trims_and_removes_duplicates() =>
        Assert.Equal(["a", "b"], SensorNames.Parse(" a, b ,a,,"));
}
