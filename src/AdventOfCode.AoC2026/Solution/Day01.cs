using AdventOfCode.Core;

namespace AdventOfCode.AoC2026.Solution;

public class Day01 : ISolution
{
    public string Name => "Dusty Shed";

    public string Part1(string inputFile)
    {
        var input = Calendar.LoadInput(inputFile);
        var result = GetOccurrences(input)
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, curr) => acc * curr.Value);
        
        return result.ToString();
    }

    public string Part2(string inputFile)
    {
        var input = Calendar.LoadInput(inputFile);
        var result = GetOccurrences(input)
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (acc, curr) => acc * curr.Key);

        return result.ToString();
    }

    private Dictionary<int, int> GetOccurrences(string input)
    {
        return input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .GroupBy(
                x => x,
                x => x,
                (num, occurrences) => (num, occurrences.Count())
            )
            .ToDictionary(x => x.num, x => x.Item2);
    }
}