using Dijkstra.NET.Graph.Simple;
using Dijkstra.NET.ShortestPath;
using Xunit.Abstractions;

namespace AdventOfCode2026.Days;

public class Day6(ITestOutputHelper output)
{
    private readonly string[] _lines = File.ReadAllLines("Data/Day6.txt");

    [Fact]
    public void Part1()
    {
        var mappings = _lines.Select(l =>
        {
            var split = l.Split('-');
            return (int.Parse(split[0]), split[1].Split(',').Select(int.Parse).ToArray());
        }).ToArray();
        
        Dictionary<int, uint> nodesMap = [];
        var graph = new Graph();

        foreach (var mapping in mappings)
        {
            foreach (var target in mapping.Item2)
            {
                if (!nodesMap.ContainsKey(mapping.Item1))
                {
                    var i = graph.AddNode();
                    nodesMap[mapping.Item1] = i;
                }
                
                if (!nodesMap.ContainsKey(target))
                {
                    var i = graph.AddNode();
                    nodesMap[target] = i;
                }

                graph.Connect(nodesMap[mapping.Item1], nodesMap[target], 1);
                graph.Connect(nodesMap[target], nodesMap[mapping.Item1], 1);
            }
        }

        var corners = nodesMap.Values
            .Where(id => graph.EdgesCount(id) == 2)
            .ToArray();
        
        // The middle is equally distant to all corners
        var middle = nodesMap.Single(node => corners
            .Select(corner => graph.Dijkstra(node.Value, corner).Distance)
            .Distinct().Count() == 1).Key;
        
        output.WriteLine(middle.ToString());
        
        Assert.Equal(1315, middle);
    }
}