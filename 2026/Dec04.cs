using VTSV.AdventOfCode.Core;

internal sealed class Dec04 : Puzzle
{
    public override long Part1()
    {
        var lines = Data.Split('\n').AsParallel();
        return lines.Sum(GetLeast);
    }

    private static long GetLeast(string input)
    {
        if (input.Count(c => c != '?') <= 1)
            return 1;
        
        for (var size = 1; size < input.Length; size++)
        {
            var chunks = input.Chunk(size).Select(c => new string(c)).ToArray();
            if (Enumerable.Range(0, size).All(i => IndexMatches(chunks, i)))
                return size;
        }

        return input.Length;
    }

    private static bool IndexMatches(string[] chunks, int i)
        => chunks.Where(c => i < c.Length).Select(c => c[i]).Where(c => c != '?').Distinct().Count() <= 1;

    public override long Part2()
    {
        var input = Data.ReplaceLineEndings("");
        return GetLeast(input);
    }
}