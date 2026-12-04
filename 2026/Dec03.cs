using VTSV.AdventOfCode.Core;

internal sealed class Dec03 : Puzzle
{
    public override long Part1()
    {
        var squares = 0;

        var rows = Data.Split('\n');
        for (var row = 0; row < rows.Length; row++)
        {
            for (var col = 0; col < rows[row].Length; col++)
            {
                if (rows[row][col] == '.')
                    continue;

                for (var nextCol = col + 1; nextCol < rows[row].Length; nextCol++)
                {
                    if (rows[row][nextCol] == '.')
                        continue;

                    var length = nextCol - col;
                    var nextRow = row + length;

                    if (nextRow >= rows.Length
                        || rows[nextRow][col] == '.'
                        || rows[nextRow][nextCol] == '.')
                        continue;

                    squares++;
                }
            }
        }

        return squares;
    }

    public override long Part2()
    {
        var squares = 0;
        var trees = new List<Position>();
        var rows = Data.Split('\n');

        for (var row = 0; row < rows.Length; row++)
        {
            for (var col = 0; col < rows[row].Length; col++)
            {
                if (rows[row][col] == '#')
                    trees.Add((row, col));
            }
        }

        for (var current = 0; current < trees.Count - 1; current++)
        {
            for (var next = current + 1; next < trees.Count; next++)
            {
                var remaining = trees[next..];

                var dX = trees[next].x - trees[current].x;
                var dY = trees[next].y - trees[current].y;

                Position p3 = dX < 0
                    ? (trees[current].y - dX, trees[current].x + dY)
                    : (trees[current].y + dX, trees[current].x - dY);
                Position p4 = dX < 0
                    ? (trees[next].y - dX, trees[next].x + dY)
                    : (trees[next].y + dX, trees[next].x - dY);

                if (remaining.Contains(p3)
                    && remaining.Contains(p4))
                    squares++;
            }
        }

        return squares;
    }
}