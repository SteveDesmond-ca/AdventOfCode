using VTSV.AdventOfCode.Core;

internal sealed class Dec02 : Puzzle
{
    private const string Rainbow = "roygbv";

    public override long Part1()
    {
        return GetDistance(Data);
    }

    private static long GetDistance(string path)
    {
        var pos = 0;
        var length = 0;

        foreach (var letter in path)
        {
            do
            {
                pos = (pos + 1) % Rainbow.Length;
                length++;

                if (!Rainbow.Contains(letter))
                    throw new ArgumentOutOfRangeException(nameof(path), $"{letter} not in {Rainbow}");
                
            } while (Rainbow[pos] != letter);
        }

        return length;
    }

    public override long Part2()
    {
        var sorted = Data
            .OrderByDescending(c => c == 'r')
            .ThenByDescending(c => c == 'v')
            .ThenByDescending(c => c == 'b')
            .ThenByDescending(c => c == 'g')
            .ThenByDescending(c => c == 'y')
            .ThenByDescending(c => c == 'o')
            .ToArray();

        var path = new string(sorted);
        return GetDistance(path);
    }
}