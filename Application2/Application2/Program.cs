using Application2.Core;
using Common.Domain;
using Common.Reporting;

var count = args.Length > 0 && int.TryParse(args[0], out var n) ? n : 1000;
var data = new SensorSimulator(seed: 1).Generate(["kitchen", "office", "garage"], count, DateTimeOffset.Now);
Console.WriteLine($"Application2 - {count} samples per sensor");
Console.WriteLine(ReportFormatter.ToTable(MeasurementAnalyzer.Summarize(data)));
