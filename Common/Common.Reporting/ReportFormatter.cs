using System.Globalization;
using System.Text;
using Common.Domain;

namespace Common.Reporting;

public static class ReportFormatter
{
    public static string ToTable(IEnumerable<MeasurementSummary> summaries)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Sensor     | Count |     Mean |   Median |   StdDev");
        sb.AppendLine("-----------+-------+----------+----------+---------");
        foreach (var s in summaries)
            sb.AppendLine(string.Create(CultureInfo.InvariantCulture,
                $"{s.Sensor,-10} | {s.Count,5} | {s.Mean,8:F3} | {s.Median,8:F3} | {s.StdDev,8:F3}"));
        return sb.ToString();
    }

    public static string ToCsv(IEnumerable<MeasurementSummary> summaries) =>
        string.Join('\n', summaries.Select(s => string.Create(CultureInfo.InvariantCulture,
            $"{s.Sensor},{s.Count},{s.Mean},{s.Median},{s.StdDev}")));

    public static string ToMarkdown(IEnumerable<MeasurementSummary> summaries)
    {
        var sb = new StringBuilder();
        sb.AppendLine("| Sensor | Count | Mean | Median | StdDev |");
        sb.AppendLine("|---|---:|---:|---:|---:|");
        foreach (var s in summaries)
            sb.AppendLine(string.Create(CultureInfo.InvariantCulture,
                $"| {s.Sensor} | {s.Count} | {s.Mean:F3} | {s.Median:F3} | {s.StdDev:F3} |"));
        return sb.ToString();
    }
}
