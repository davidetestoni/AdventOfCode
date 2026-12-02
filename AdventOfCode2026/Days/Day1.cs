using Xunit.Abstractions;

namespace AdventOfCode2026.Days;

public class Day1(ITestOutputHelper output)
{
    private readonly string[] _lines = File.ReadAllLines("Data/Day1.txt");

    [Fact]
    public void Part1()
    {
        var topIds = _lines.Select(long.Parse)
            .CountBy(x => x)
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Select(y => y.Key)
            .ToList();

        var total = topIds.Aggregate(1L, (agg, elem) => agg * elem);
        
        output.WriteLine(total.ToString());
        
        Assert.Equal(329571312L, total);
    }

    [Fact]
    public void Part2()
    {
        var bottomIds = _lines.Select(long.Parse)
            .CountBy(x => x)
            .OrderBy(x => x.Value)
            .Take(3)
            .Select(y => y.Key)
            .ToList();

        var total = bottomIds.Aggregate(1L, (agg, elem) => agg * elem);
        
        output.WriteLine(total.ToString());
        
        Assert.Equal(158870400L, total);
    }
}
