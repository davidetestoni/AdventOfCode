using System.Text.RegularExpressions;
using MathNet.Numerics.LinearAlgebra;
using Xunit.Abstractions;

namespace AdventOfCode2026.Days;

public class Day7(ITestOutputHelper output)
{
    private readonly string[] _lines = File.ReadAllLines("Data/Day7.txt");

    [Fact]
    public void Part1()
    {
        var directives = _lines.Select(ParseDirective).ToArray();
        var variables = directives.SelectMany<Directive, string>(d => d switch
        {
            AbsoluteCoordsDirective a => [a.Location],
            RelativeCoordsDirective r => [r.Location, r.From],
            HalfwayBetweenDirective h => [h.Location, h.From, h.To],
            _ => throw new NotImplementedException()
        }).Distinct().ToArray();
        
        // We could build a dependency graph here, or we can use a system of linear
        // equations, but we have to use SVD because there are also useless equations
        // (e.g. "G is +0,-0 from H", but neither G nor H appear anywhere else, so they
        // can assume any value and the equation would have infinitely many solutions).
        // https://en.wikipedia.org/wiki/Singular_value_decomposition
        
        // Note: solving the linear system ended up being quite slow, so the
        // dependency graph would have been the smarter choice...

        var solutions = SolveSystem(directives, variables, out var map);

        var shovel = solutions[map["SHOVEL"]];
        
        output.WriteLine(shovel.ToString());
        
        Assert.Equal(11063, shovel.x);
        Assert.Equal(10112, shovel.y);
    }

    [Fact]
    public void Part2()
    {
        var directives = _lines.Select(ParseDirective).ToArray();
        var variables = directives.SelectMany<Directive, string>(d => d switch
        {
            AbsoluteCoordsDirective a => [a.Location],
            RelativeCoordsDirective r => [r.Location, r.From],
            HalfwayBetweenDirective h => [h.Location, h.From, h.To],
            _ => throw new NotImplementedException()
        }).Distinct().ToArray();
        
        var solutions = SolveSystem(directives, variables, out var map);

        var barrel = solutions[map["X"]];
        
        output.WriteLine(barrel.ToString());
        
        Assert.Equal(19168, barrel.x);
        Assert.Equal(18757, barrel.y);
    }

    private static (int x, int y)[] SolveSystem(
        Directive[] directives, string[] variables, out Dictionary<string, int> map)
    {
        map = variables.Select((v, i) => new { Value = v, Index = i })
            .ToDictionary(x => x.Value, x => x.Index);

        // There are 2 equations per directive (on x and y), but since coefficients
        // are the same, we reuse them so the system ends up being smaller
        var coefficients = new double[directives.Length, variables.Length];
        var constantsX = new double[directives.Length];
        var constantsY = new double[directives.Length];
        
        for (var i = 0; i < directives.Length; i++)
        {
            var directive = directives[i];
            
            // a_x = 5 AND a_y = -2
            if (directive is AbsoluteCoordsDirective a)
            {
                coefficients[i, map[a.Location]] = 1;
                constantsX[i] = a.X;
                constantsY[i] = a.Y;
            }
            
            // b_x = a_x +17 -> b_x - a_x = +17
            // b_y = a_y -6  -> b_y - a_y = -6
            else if (directive is RelativeCoordsDirective r)
            {
                coefficients[i, map[r.Location]] = 1;
                coefficients[i, map[r.From]] = -1;
                constantsX[i] = r.DeltaX;
                constantsY[i] = r.DeltaY;
            }
            
            // c_x = (a_x + b_x) / 2 -> 2c_x - a_x - b_x = 0
            // c_y = (a_y + b_y) / 2 -> 2c_y - a_y - b_y = 0
            else if (directive is HalfwayBetweenDirective h)
            {
                coefficients[i, map[h.Location]] = 2;
                coefficients[i, map[h.From]] = -1;
                coefficients[i, map[h.To]] = -1;
            }
        }

        var solutionsX = Matrix<double>.Build.DenseOfArray(coefficients)
            .Svd().Solve(Vector<double>.Build.Dense(constantsX));
        
        var solutionsY = Matrix<double>.Build.DenseOfArray(coefficients)
            .Svd().Solve(Vector<double>.Build.Dense(constantsY));
        
        return
        [
            .. solutionsX.Zip(solutionsY)
                .Select(s => ((int)Math.Round(s.First), (int)Math.Round(s.Second)))
        ];
    }

    private static Directive ParseDirective(string line)
    {
        if (line.Contains("at"))
        {
            var match = Regex.Match(line, @"^([A-Z]+) is at ([+-]?\d+),([+-]?\d+)$");
            return new AbsoluteCoordsDirective(
                match.Groups[1].Value,
                int.Parse(match.Groups[2].Value),
                int.Parse(match.Groups[3].Value));
        }

        if (line.Contains("from"))
        {
            var match = Regex.Match(line, @"^([A-Z]+) is ([+-]?\d+),([+-]?\d+) from ([A-Z]+)$");
            return new RelativeCoordsDirective(
                match.Groups[1].Value,
                match.Groups[4].Value,
                int.Parse(match.Groups[2].Value),
                int.Parse(match.Groups[3].Value));
        }

        if (line.Contains("between"))
        {
            var match = Regex.Match(line, "^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$");
            return new HalfwayBetweenDirective(
                match.Groups[1].Value,
                match.Groups[2].Value,
                match.Groups[3].Value);
        }
        
        throw new FormatException("Invalid directive");
    }

    private abstract record Directive;
    private record AbsoluteCoordsDirective(string Location, int X, int Y) : Directive;
    private record RelativeCoordsDirective(string Location, string From, int DeltaX, int DeltaY) : Directive;
    private record HalfwayBetweenDirective(string Location, string From, string To) : Directive;
}