using Application3.Geometry;
using Platform.Core;

var sides = Guard.InRange(args.Length > 0 && int.TryParse(args[0], out var n) ? n : 6, 3, 10_000, "sides");
var polygon = Polygon.Regular(sides, 1);
Console.WriteLine($"Application3 - regular {sides}-gon with radius 1");
Console.WriteLine($"Area:      {polygon.Area():F6}");
Console.WriteLine($"Perimeter: {polygon.Perimeter():F6}");
