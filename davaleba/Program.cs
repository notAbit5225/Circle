
using Work.Models;

Circle circle = new Circle();


circle.Radius = -2.3;

Console.WriteLine(); 


circle.Radius = 5.0;

Console.WriteLine($"Radius: {circle.Radius}");
Console.WriteLine($"Area: {circle.Area:F2}");
Console.WriteLine($"Perimeter: {circle.Perimeter:F2}");