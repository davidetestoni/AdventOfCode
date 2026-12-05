using System.Text.RegularExpressions;
using AdventOfCode.Utils;
using Xunit.Abstractions;

namespace AdventOfCode2026.Days;

public class Day5(ITestOutputHelper output)
{
    private readonly string _text = File.ReadAllText("Data/Day5.txt");

    [Fact]
    public void Part1()
    {
        var buttons = _text.Split(' ').Select(ParseButton).ToArray();
        var seen = new HashSet<string>(["0"]);

        foreach (var combo in buttons.Variations(1, 3, withRepetition: true))
        {
            seen.Add(combo.Aggregate("0", (current, button) => button.Process(current)));
        }

        var total = seen.Sum(long.Parse);
        
        output.WriteLine(total.ToString());
        
        Assert.Equal(22560, total);
    }

    [Fact]
    public void Part2()
    {
        var buttons = _text.Split(' ').Select(ParseButton).ToArray();
        var seen = new HashSet<string>(["0"]);
        var deadEnds = new HashSet<(string, Button)>();
        
        Explore(seen, buttons, "0", deadEnds);
        
        var total = seen.Sum(long.Parse);
        
        output.WriteLine(total.ToString());
        
        Assert.Equal(38494475, total);
    }

    private static void Explore(HashSet<string> seen, Button[] buttons, string input, HashSet<(string, Button)> deadEnds)
    {
        foreach (var button in buttons.Where(b => !deadEnds.Contains((input, b))))
        {
            var processed = button.Process(input);

            if (seen.Contains(processed))
            {
                continue;
            }
            
            if (processed.Length <= 4)
            {
                seen.Add(processed);
                Explore(seen, buttons, processed, deadEnds);
            }
            else
            {
                deadEnds.Add((input, button));
                Explore(seen, buttons, input, deadEnds);
            }
        }
    }

    private static Button ParseButton(string button)
    {
        var match = Regex.Match(button, @"\[(\d+)\]");
        if (match.Success) return new SimpleButton(int.Parse(match.Groups[1].Value));
        
        match = Regex.Match(button, @"\[\*(\d+)\]");
        if (match.Success) return new MultiplyButton(int.Parse(match.Groups[1].Value));
        
        match = Regex.Match(button, @"\[/(\d+)\]");
        if (match.Success) return new DivideButton(int.Parse(match.Groups[1].Value));
        
        match = Regex.Match(button, @"\[(\d+)->(\d+)\]");
        if (match.Success) return new ReplaceButton(match.Groups[1].Value, match.Groups[2].Value);
        
        if (button == "[oct]") return new OctalButton();
        return new BackspaceButton();
    }

    private abstract record Button
    {
        public virtual string Process(string input) => throw new NotImplementedException();
    }

    private record SimpleButton(int Value) : Button
    {
        public override string Process(string input) => input == "0" ? Value.ToString() : input + Value;
        public override string ToString() => $"[{Value}]";
    }

    private record MultiplyButton(int Value) : Button
    {
        public override string Process(string input) => (long.Parse(input) * Value).ToString();
        public override string ToString() => $"[*{Value}]";
    }

    private record DivideButton(int Value) : Button
    {
        public override string Process(string input) => input == "0" ? "0" : (long.Parse(input) / Value).ToString();
        public override string ToString() => $"[/{Value}]";
    }

    private record ReplaceButton(string From, string To) : Button
    {
        public override string Process(string input) => input.Replace(From, To);
        public override string ToString() => $"[{From}->{To}]";
    }

    private record OctalButton : Button
    {
        public override string Process(string input) => Convert.ToString(long.Parse(input), 8);
        public override string ToString() => "[oct]";
    }

    private record BackspaceButton : Button
    {
        public override string Process(string input) => input.Length < 2 ? "0" : input[..^1];
        public override string ToString() => "[bksp]";
    }
}