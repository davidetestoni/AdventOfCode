using Xunit.Abstractions;

namespace AdventOfCode2026.Days;

public class Day4(ITestOutputHelper output)
{
    private readonly string[] _lines = File.ReadAllLines("Data/Day4.txt");

    [Fact]
    public void Part1()
    {
        var barcodes = _lines.Select(x => x.ToCharArray()).ToArray();

        var total = barcodes.Sum(CalcInstructions);
        
        output.WriteLine(total.ToString());
        
        Assert.Equal(7874, total);
    }

    [Fact]
    public void Part2()
    {
        var barcode = _lines.SelectMany(x => x.ToCharArray()).ToArray();

        var total = CalcInstructions(barcode);
        
        output.WriteLine(total.ToString());
        
        Assert.Equal(1772, total);
    }

    private static int CalcInstructions(char[] barcode)
    {
        var wildcardsCount = barcode.Count(c => c == '?');

        // Trivial cases that are very slow (and useless) to bruteforce
        if (wildcardsCount == barcode.Length || wildcardsCount == barcode.Length - 1)
        {
            return 1;
        }
        
        return Enumerable.Range(1, barcode.Length)
            .First(i => IsValidSequence(barcode[..i], barcode));
    }
    
    private static bool IsValidSequence(char[] sequence, char[] barcode)
    {
       
        for (var i = 0; i < sequence.Length; i++)
        {
            char? wildcard = null;
            
            for (var j = sequence.Length + i; j < barcode.Length; j += sequence.Length)
            {
                // If neither is a wildcard, compare them
                if (sequence[i] != '?' && barcode[j] != '?' && barcode[j] != sequence[i])
                {
                    return false;
                }

                // If the sequence is wildcard...
                if (sequence[i] == '?' && barcode[j] != '?')
                {
                    // ...and we never set the wildcard's value, set it now
                    if (wildcard is null)
                    {
                        wildcard = barcode[j];
                    }
                    // ...and we already saw the wildcard value, compare with that
                    else
                    {
                        if (barcode[j] != wildcard)
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }
}