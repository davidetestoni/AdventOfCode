using AdventOfCode.Utils;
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
    
    [Fact]
    public void Part2()
    {
        var mappings = _lines.Select(l =>
        {
            var split = l.Split('-');
            return (int.Parse(split[0]), split[1].Split(',').Select(int.Parse).ToArray());
        }).ToArray();

        // Treat this like a jigsaw puzzle (there must be a way to do it with the graph
        // as well, but I can't find it right now)
        Dictionary<int, HashSet<int>> connections = [];

        foreach (var mapping in mappings)
        {
            foreach (var target in mapping.Item2)
            {
                if (!connections.ContainsKey(mapping.Item1))
                {
                    connections[mapping.Item1] = [];
                }
                
                connections[mapping.Item1].Add(target);

                if (!connections.ContainsKey(target))
                {
                    connections[target] = [];
                }
                
                connections[target].Add(mapping.Item1);
            }
        }
        
        // Since we know there's a "middle of the grid",
        // the grid is a square of odd side
        var side = (int)Math.Sqrt(connections.Count);
        Assert.NotEqual(0, side % 2);
        var puzzle = Enumerable.Repeat(0, side)
            .Select(_ => Enumerable.Repeat(0, side).ToArray()).ToArray();
        
        // Let's start with a corner
        var corner = connections.First(x => x.Value.Count == 2).Key;
        HashSet<int> piecesLeft = [.. connections.Keys.Except([corner])];
        puzzle[0][0] = corner;

        var previous = corner;
        var perimeter = side * 4 - 4;
        
        // Now let's populate the frame walking clockwise from the corner,
        // placing pieces with at most 3 connections (a.k.a. frame pieces) that
        // are connected with the previous one
        foreach (var cell in puzzle.PerimeterCells().Skip(1).Take(perimeter - 1))
        {
            var next = connections[previous].First(id =>
                piecesLeft.Contains(id) && connections[id].Count <= 3);

            puzzle[cell.Y][cell.X] = next;
            piecesLeft.Remove(next);
            previous = next;
        }
        
        // Now let's populate the rest, row by row, except for the first and last
        // one, and except for the first and last column
        foreach (var row in puzzle.Rows().Skip(1).Take(side - 2))
        {
            foreach (var cell in row.Skip(1).Take(side - 2))
            {
                // The top and left pieces are already present, so let's look at
                // those and find their common neighbor
                var top = puzzle.AboveCell(cell)!;
                var left = puzzle.LeftCell(cell)!;

                // top and left share 2 connections, but one is guaranteed to already
                // be filled, so there's only 1 left
                var candidate = connections[top.Value].Intersect(connections[left.Value])
                    .Where(piecesLeft.Contains)
                    .Single();
                
                puzzle[cell.Y][cell.X] = candidate;
                piecesLeft.Remove(candidate);
            }
        }
        
        // Now we need to find out the correct flip and rotation to apply
        // (we could definitely be a bit more memory efficient here...)
        var rot90 = puzzle.Rotate();
        var rot180 = rot90.Rotate();
        var rot270 = rot180.Rotate();

        List<int[][]> combinations = [
            puzzle,
            rot90,
            rot180,
            rot270,
            puzzle.Flip(),
            rot90.Flip(),
            rot180.Flip(),
            rot270.Flip()
        ];

        var dx = 0;
        var dy = 0;

        var correct = combinations.First(m =>
        {
            // Getting the cell at (47,30) doesn't work because it's out of bounds,
            // these are world coordinates, so we have to account for the offset
            var light1 = m.Cells().Single(c => c.Value == 1);
            dx = 47 - light1.X;
            dy = 30 - light1.Y;
            
            var light2 = m.Cells().Single(c => c.Value == 2);
            if (29 - light2.X != dx) return false;
            if (59 - light2.Y != dy) return false;
            
            var light3 = m.Cells().Single(c => c.Value == 3);
            if (56 - light3.X != dx) return false;
            if (35 - light3.Y != dy) return false;

            return true;
        });

        var targetCell = correct.Cells().Single(c => c.Value == 2026);
        
        output.WriteLine($"{targetCell.X + dx},{targetCell.Y + dy}");
        
        Assert.Equal(33, targetCell.X + dx);
        Assert.Equal(51, targetCell.Y + dy);
    }
}