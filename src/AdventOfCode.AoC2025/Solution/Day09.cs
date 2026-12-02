using System.Numerics;
using AdventOfCode.Core;

namespace AdventOfCode.AoC2025.Solution;

public class Day09 : ISolution
{
    public string Name => "Movie Theater";
    
    public string Part1(string inputFile)
    {
        var input = Calendar.LoadInput(inputFile);
        var points = ParsePoints(input);
        var rectangles = GetPossibleRectangles(points);
        var maxArea = CalculateArea(rectangles.First());
        
        return maxArea.ToString();
    }

    public string Part2(string inputFile)
    {
        var input = Calendar.LoadInput(inputFile);
        var points = ParsePoints(input);
        var boundaries = GetBoundaries(points);
        var rectangles = GetPossibleRectangles(points);
        
        var maxArea = rectangles
            .Where(r => !boundaries.All(b => Collision(r, b)))
            .Select(CalculateArea)
            .First();
        
        return maxArea.ToString();
    }

    private static Rectangle[] GetBoundaries(Complex[] points)
    {
        return points.Zip(points.Prepend(points.Last()))
            .Select(p => RectangleFromPoints(p.First, p.Second))
            .ToArray();
    }
    
    private static Complex[] ParsePoints(string input)
    {
        return input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Select(split => split[0] + Complex.ImaginaryOne * split[1])
            .ToArray();
    }

    private static Rectangle[] GetPossibleRectangles(Complex[] points)
    {
        return points.SelectMany(p1 => points.Select(p2 => RectangleFromPoints(p1, p2)))
            .OrderByDescending(CalculateArea)
            .ToArray();
    }
    
    private static Rectangle RectangleFromPoints(Complex pointA, Complex pointB)
    {
        var top = (long)Math.Min(pointA.Imaginary, pointB.Imaginary);
        var bottom = (long)Math.Max(pointA.Imaginary, pointB.Imaginary);
        var left = (long)Math.Min(pointA.Real, pointB.Real);
        var right = (long)Math.Max(pointA.Real, pointB.Real);
        
        return new Rectangle(top, left, bottom, right);
    }

    private static long CalculateArea(Rectangle rectangle) => (rectangle.Bottom - rectangle.Top + 1) * (rectangle.Right - rectangle.Left + 1);

    private static bool Collision(Rectangle a, Rectangle b)
    {
        var collisionLeft = a.Right <= b.Left;
        var collisionRight = a.Left >= b.Right;
        var collisionAbove = a.Bottom <= b.Top;
        var collisionBelow = a.Top >= b.Bottom;
        
        return !(collisionLeft || collisionRight || collisionAbove || collisionBelow);
    }
    
    private readonly struct Rectangle(long top, long left, long bottom, long right)
    {
        public long Top { get; } = top;
        public long Left { get; } =  left;
        public long Bottom { get; } = bottom;
        public long Right { get; } = right;
    }
}