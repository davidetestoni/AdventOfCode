using Xunit.Abstractions;

namespace AdventOfCode2026.Days;

public class Day8(ITestOutputHelper output)
{
    private readonly string[] _lines = File.ReadAllLines("Data/Day8.txt");

    [Fact]
    public void Part1()
    {
        var seed = _lines[0][6..];
        var start = int.Parse(_lines[1][16..]);
        var length = int.Parse(_lines[2][17..]);

        var password = seed;
        var n = 1;

        while (password.Length < start + length)
        {
            password += new string(password[(n - 1)..(n * 2 - 1)].Reverse().ToArray());
            n++;
        }
        
        password = password[(start - 1)..(start - 1 + length)];
        
        output.WriteLine($"Password: {password}");
        
        Assert.Equal("jbcdhvdfvbcdfnjb", password);
    }

    [Fact]
    public void Part2()
    {
        var seed = _lines[0][6..];
        const long offset = 100000000000000L;
        var start = long.Parse(_lines[1][16..]) + offset;
        var length = int.Parse(_lines[2][17..]);
        
        var password = "";
        
        // Note: the convention is that lengths and positions will be relative
        // to the seed, not absolute.
        
        // For N = 1, 2, 3, 4, 5, 6, ... the string length is
        // 1, 3, 6, 10, 15, 21 a.k.a. the summation of the first N integers.
        // We can use the Gauss formula N(N+1)/2 to calculate the sum.
        // So if the string has length k, we can write N(N+1)/2=k.
        // So, 1/2 N^2 + 1/2 N - k = 0 and using the quadratic formula we solve for N.
        // x = -b +- sqrt(b^2 - 4ac)/2a
        // N = -1/2 + sqrt(1/4 + 2k) = (sqrt(1 + 8k) - 1)/2
        
        // Note: since we also want other positions added in the same step to map to
        // the same N, we must round up (e.g., position 5 is N=3 not N=2).

        // For each position in the final string, we need to calculate where
        // it came from, iteratively, until we can map it to a position in the seed.
        for (var i = start - seed.Length; i < start + length - seed.Length; i++)
        {
            // For example, at step N=6 we know that the FIRST character (position 21
            // INCLUDING THE SEED) must have come from position 11 (skip 5
            // and take 6) so the formula for the position is p = 2N - 1
            // The second character comes from p = 2N - 2
            // The third from p = 2N - 3 and so on
            // This is an absolute position, so we also need to make it relative
            
            var p = i;
            var n = FindStep(p);

            while (p > 0)
            {
                // In iteration nCurr, we added nCurr characters. We need to find
                // where p's position is with respect to the previous string length.
                
                var prevLength = (n - 1) * n / 2; // previous string length
                var delta = p - prevLength; // find offset from string start
                
                p = n * 2 - delta - seed.Length;
                n = FindStep(p);
            }

            unchecked
            {
                password += seed[(int)p + seed.Length - 1];
            }
        }
        
        output.WriteLine($"Password: {password}");
        
        Assert.Equal("fdhvnjbbvfnjbcdh", password);

        return;
        
        static long FindStep(long pos) => (long)Math.Ceiling((Math.Sqrt(1 + 8 * pos) - 1) / 2);
    }
}