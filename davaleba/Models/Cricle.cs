
namespace Work.Models;

internal class Circle
{
    private double radius;

    public double Radius
    {
        get => radius;
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Radius cant be negative.");
            }
            else
            {
                radius = value;
            }
        }
    }

    public double Area
    {
        get
        {
            return Math.PI * radius * radius;
        }
    }

    public double Perimeter
    {
        get
        {
            return 2 * Math.PI * radius;
        }
    }
}