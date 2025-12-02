using System;

public class Rectangle
{
    private double length;
    private double breadth;

    public double Length
    {
        get => length;
        set => length = value;
    }

    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }

    public double CalculateArea() => length * breadth;

    public double CalculatePerimeter() => 2 * (length + breadth);
}

class Program
{
    static void Main()
    {
        Rectangle r = new Rectangle();

        r.Length = 10;
        r.Breadth = 5;

        Console.WriteLine($"Length: {r.Length}");
        Console.WriteLine($"Breadth: {r.Breadth}");
        Console.WriteLine($"Area: {r.CalculateArea()}");
        Console.WriteLine($"Perimeter: {r.CalculatePerimeter()}");
    }
}