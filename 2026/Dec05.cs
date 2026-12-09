using System.Text.RegularExpressions;
using VTSV.AdventOfCode.Core;

internal sealed class Dec05 : Puzzle
{
    public override long Part1()
    {
        var buttons = Data.Split(' ').Select(c => c[1..^1]).ToArray();
        var nums = new List<long>();
        foreach (var b1 in buttons)
        {
            foreach (var b2 in buttons)
            {
                foreach (var b3 in buttons)
                {
                    var num = 0L;
                    num = Push(b1, num);
                    num = Push(b2, num);
                    num = Push(b3, num);
                    nums.Add(num);
                }
            }
        }

        return nums.Distinct().Sum();
    }

    private static long Push(string button, long num)
        => Regex.IsMatch(button, @"^\d$") ? long.Parse(num + button)
            : Regex.IsMatch(button, @"^\*\d$") ? num * long.Parse(button[1..])
            : Regex.IsMatch(button, @"^\/\d$") ? num / long.Parse(button[1..])
            : Regex.IsMatch(button, @"^\d->\d$") ? long.Parse(num.ToString().Replace(button[0], button[^1]))
            : button == "oct" ? long.Parse(Convert.ToString(num, 8))
            : button == "bksp" ? (num < 10 ? 0 : long.Parse(num.ToString()[..^1]))
            : throw new NotImplementedException($"Unknown command: {button}");

    public override long Part2()
    {
        var buttons = Data.Split(' ').Select(c => c[1..^1]).ToArray();

        var nums = new List<long> { 0 };
        var newNums = new List<long> { 0 };

        while (newNums.Count != 0)
        {
            newNums =
            [
                .. nums.SelectMany(num => buttons.Select(b => Push(b, num)).Distinct().Where(n => !nums.Contains(n) && n < 10000)).Distinct()
            ];
            nums.AddRange(newNums);
        }

        return nums.Distinct().Sum();
    }
}