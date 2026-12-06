namespace Solutions;

public class Day01 : IDay
{
    // Part 1:
    // Input: string
    // 1. Get the three most common IDs
    // 2. Multiply them together and return the result
    public string Part1(string input)
    {
        var ids = Parse(input);
        var frequency = new Dictionary<string, int>();

        foreach (var id in ids)
        {
            if (!frequency.TryAdd(id, 1)) frequency[id]++;
        }

        var top3 = frequency
            .OrderByDescending(x => x.Value)
            .Select(x => int.Parse(x.Key))
            .Take(3)
            .ToList();

        return top3.Aggregate(1, (acc, x) => acc * x).ToString();
    }

    // Part 1:
    // Input: string
    // 1. Get the three LEAST common IDs
    // 2. Multiply them together and return the result
    public string Part2(string input)
    {
        var ids = Parse(input);
        var frequency = new Dictionary<string, int>();

        foreach (var id in ids)
        {
            if (!frequency.TryAdd(id, 1)) frequency[id]++;
        }

        var top3 = frequency
            .OrderBy(x => x.Value)
            .Select(x => int.Parse(x.Key))
            .Take(3)
            .ToList();

        return top3.Aggregate(1, (acc, x) => acc * x).ToString();
    }

    private static string[] Parse(string input)
    {
        return input.Split(
            ["\r\n", "\r", "\n"],
            StringSplitOptions.None
        );
    }
}