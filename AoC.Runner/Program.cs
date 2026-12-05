using System.Diagnostics;
using Solutions;

var days = typeof(IDay).Assembly.GetTypes()
    .Where(t => typeof(IDay).IsAssignableFrom(t) && !t.IsAbstract)
    .ToDictionary(t => int.Parse(t.Name[3..]), t => t);

var dayNum = args.Length > 0 ? int.Parse(args[0]) : days.Keys.Max();

if (!days.TryGetValue(dayNum, out var type))
{
    Console.WriteLine($"Day {dayNum} not found");
    return;
}

var path = Path.Combine("inputs", $"day{dayNum:D2}.txt");
if (!File.Exists(path))
{
    Console.WriteLine($"Missing input: {Path.GetFullPath(path)}");
    return;
}

var input = File.ReadAllText(path).ReplaceLineEndings("\n").TrimEnd();
var day = (IDay)Activator.CreateInstance(type)!;

Run("Part 1", () => day.Part1(input));
Run("Part 2", () => day.Part2(input));

return;

static void Run(string label, Func<string> part)
{
    var sw = Stopwatch.StartNew();
    try
    {
        var result = part();
        Console.WriteLine($"{label}: {result} ({sw.Elapsed.TotalMilliseconds:F1} ms)");
    }
    catch (NotImplementedException)
    {
        Console.WriteLine($"{label}: not implemented");
    }
}