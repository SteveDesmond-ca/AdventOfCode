using VTSV.AdventOfCode.Core;

internal sealed class Dec01 : Puzzle
{
    public override long Part1()
    {
        var ids = GetIDs()
            .OrderByDescending(g => g.Count())
            .Take(3)
            .ToArray();
        
        return ids[0].Key * ids[1].Key * ids[2].Key;
    }

    private IEnumerable<IGrouping<long, long>> GetIDs()
    {
        return Data
            .Split('\n')
            .Select(long.Parse)
            .GroupBy(id => id);
    }

    public override long Part2()
    {
        var ids = GetIDs()
            .OrderBy(g => g.Count())
            .Take(3)
            .ToArray();
        
        return ids[0].Key * ids[1].Key * ids[2].Key;
    }
}