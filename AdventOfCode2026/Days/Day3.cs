using AdventOfCode.Utils;
using Xunit.Abstractions;
using Square = (
    AdventOfCode.Utils.Cell<char>,
    AdventOfCode.Utils.Cell<char>,
    AdventOfCode.Utils.Cell<char>,
    AdventOfCode.Utils.Cell<char>
    ); 

namespace AdventOfCode2026.Days;

public class Day3(ITestOutputHelper output)
{
    private readonly string[] _lines = File.ReadAllLines("Data/Day3.txt");

    [Fact]
    public void Part1()
    {
        var matrix = _lines.Select(l => l.ToCharArray()).ToArray();
        var squares = new HashSet<Square>();

        foreach (var topLeft in matrix.Cells())
        {
            if (topLeft != '#')
            {
                continue;
            }

            foreach (var topRight in matrix.RightCells(topLeft).Where(c => c == '#'))
            {
                var dist = topRight.X - topLeft.X;

                if (topRight.Y + dist >= matrix.Length)
                {
                    continue;
                }
                
                var bottomRight = matrix.At(topRight.Y + dist, topRight.X);
                var bottomLeft = matrix.At(topLeft.Y + dist, topLeft.X);

                if (bottomRight != '#' || bottomLeft != '#')
                {
                    continue;
                }
                
                squares.Add((topLeft, topRight, bottomRight, bottomLeft));
            }
        }
        
        output.WriteLine(squares.Count.ToString());
        
        Assert.Equal(357, squares.Count);
    }

    [Fact]
    public void Part2()
    {
        var matrix = _lines.Select(l => l.ToCharArray()).ToArray();
        var squares = new HashSet<Square>();

        foreach (var topLeft in matrix.Cells())
        {
            if (topLeft != '#')
            {
                continue;
            }

            foreach (var topRight in matrix.Cells()
                         .Where(c => c.X > topLeft.X && c.Y >= topLeft.Y && c == '#'))
            {
                var deltaX = topRight.X - topLeft.X;
                var deltaY = topRight.Y - topLeft.Y;

                // Check if bottomRight or bottomLeft are out of bounds
                if (topRight.Y + deltaX >= matrix.Length || topLeft.X - deltaY < 0)
                {
                    continue;
                }
                
                var bottomRight = matrix.At(topRight.Y + deltaX, topRight.X - deltaY);
                var bottomLeft = matrix.At(topLeft.Y + deltaX, topLeft.X - deltaY);

                if (bottomRight != '#' || bottomLeft != '#')
                {
                    continue;
                }
                
                squares.Add((topLeft, topRight, bottomRight, bottomLeft));
            }
        }
        
        output.WriteLine(squares.Count.ToString());
        
        Assert.Equal(1588, squares.Count);
    }
}