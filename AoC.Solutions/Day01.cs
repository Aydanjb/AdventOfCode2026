namespace Solutions;

public class Day01 : IDay
{
    // Part 1:
    // Input: string
    // 1. Get the three most common IDs
    // 2. Multiply them together and return the result
    public string Part1(string input) => ProductOfIds(input, true);

    // Part 2:
    // Input: string
    // 1. Get the three LEAST common IDs
    // 2. Multiply them together and return the result
    public string Part2(string input) => ProductOfIds(input, false);

    public static string[] Parse(string input)
    {
        return input.Split(
            ["\r\n", "\r", "\n"],
            StringSplitOptions.RemoveEmptyEntries
        );
    }

    public static Dictionary<string, int> CountFrequencies(string input)
    {
        var frequency = new Dictionary<string, int>();
        foreach (var id in Parse(input))
        {
            if (!frequency.TryAdd(id, 1)) frequency[id]++;
        }

        return frequency;
    }

    private static string ProductOfIds(string input, bool mostCommon)
    {
        var frequency = CountFrequencies(input);

        var ordered = mostCommon 
            ? frequency.OrderByDescending(x => x.Value) 
            : frequency.OrderBy(x => x.Value);

        return ordered
            .Take(3)
            .Select(x => int.Parse(x.Key))
            .Aggregate(1, (acc, x) => acc * x)
            .ToString();
    }
}