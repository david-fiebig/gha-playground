using System.Globalization;
using System.Windows;
using Application1.Core;
using Common.Reporting;
using Common.Domain;
using Platform.Mathematics;

namespace Application1;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    private void OnSimulate(object sender, RoutedEventArgs e)
    {
        var speed = double.Parse(SpeedBox.Text, CultureInfo.InvariantCulture);
        var angle = double.Parse(AngleBox.Text, CultureInfo.InvariantCulture) * Math.PI / 180;
        var calc = new TrajectoryCalculator();
        var velocity = new Vector2(speed * Math.Cos(angle), speed * Math.Sin(angle));
        const double dt = 0.01;
        var points = calc.Simulate(velocity, dt);
        var summary = MeasurementAnalyzer.Summarize(calc.ToMeasurements(points, DateTimeOffset.Now, dt));
        Output.Text = $"Range: {points[^1].X:F2} m{Environment.NewLine}{Environment.NewLine}{ReportFormatter.ToTable(summary)}";
    }
}
