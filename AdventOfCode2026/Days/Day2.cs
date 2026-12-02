using Xunit.Abstractions;

namespace AdventOfCode2026.Days;

public class Day2(ITestOutputHelper output)
{
    private readonly string[] _lines = File.ReadAllLines("Data/Day2.txt");

    private readonly Dictionary<char, int> _mapping = new()
    {
        ['r'] = 0,
        ['o'] = 1,
        ['y'] = 2,
        ['g'] = 3,
        ['b'] = 4,
        ['v'] = 5,
    };

    private int CalcDistance(int pos, int wp)
    {
        var modPos = pos % _mapping.Count;
        var modWp = wp % _mapping.Count;

        return modWp > modPos
            ? modWp - modPos
            : _mapping.Count - modPos + modWp;
    }

    [Fact]
    public void Part1()
    {
        var path = _lines.First()
            .ToCharArray()
            .Select(x => _mapping[x])
            .ToArray();
        
        var distance = path.Aggregate(0, (agg, wp) => agg + CalcDistance(agg, wp));
        
        output.WriteLine(distance.ToString());
        
        Assert.Equal(3225, distance);
    }

    [Fact]
    public void Part2()
    {
        var commands = _lines.First()
            .ToCharArray()
            .Select(x => _mapping[x])
            .CountBy(x => x)
            .ToDictionary();

        var pos = 0;

        while (commands.Count > 0)
        {
            var cmd = commands
                .MaxBy(x => CalcDistance(pos, x.Key))
                .Key;

            pos += CalcDistance(pos, cmd);
            commands[cmd]--;

            if (commands[cmd] == 0)
            {
                commands.Remove(cmd);
            }
        }
        
        output.WriteLine(pos.ToString());
        
        Assert.Equal(5455, pos);
    }
}