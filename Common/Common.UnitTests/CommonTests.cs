using Common.Domain;
using Common.Reporting;

namespace Common.UnitTests;

public class CommonTests
{
    private static readonly DateTimeOffset T0 = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Summarize_groups_by_sensor()
    {
        var result = MeasurementAnalyzer.Summarize([
            new("b", T0, 1), new("a", T0, 2), new("a", T0, 4)]);
        Assert.Equal(["a", "b"], result.Select(r => r.Sensor));
        Assert.Equal(3, result[0].Mean, 10);
    }

    [Fact]
    public void Csv_contains_one_line_per_sensor()
    {
        var csv = ReportFormatter.ToCsv([new("a", 1, 1, 1, 0), new("b", 2, 2, 2, 0)]);
        Assert.Equal(2, csv.Split('\n').Length);
    }

    [Fact]
    public void Table_has_header() => Assert.StartsWith("Sensor", ReportFormatter.ToTable([]));

    [Fact]
    public void Markdown_has_header_separator_and_rows()
    {
        var lines = ReportFormatter.ToMarkdown([new("a", 1, 1, 1, 0)]).TrimEnd().Split(Environment.NewLine);
        Assert.Equal(3, lines.Length);
        Assert.StartsWith("| a |", lines[2]);
    }
}
