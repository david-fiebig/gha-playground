using Application2.Core;
using Common.Domain;
using Common.Reporting;

var count = args.Length > 0 && int.TryParse(args[0], out var n) ? n : 1000;
var sensors = SensorNames.Parse(args.Length > 1 ? args[1] : "kitchen,office,garage");
var data = new SensorSimulator(seed: 1).Generate(sensors, count, DateTimeOffset.Now);
Console.WriteLine($"Application2 - {count} samples for {sensors.Count} sensors");
Console.WriteLine(ReportFormatter.ToTable(MeasurementAnalyzer.Summarize(data)));
