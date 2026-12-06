using Solutions;
using Spectre.Console;
using Spectre.Console.Rendering;

var input = File.ReadAllText(Path.Combine("inputs", "day01.txt"))
    .ReplaceLineEndings("\n").TrimEnd();

var max = Day01.CountFrequencies(input).Values.Max();
var ids = Day01.Parse(input);
var freq = new Dictionary<string, int>();

AnsiConsole.Live(BuildFrame(0)).Start(ctx =>
{
    for (var i = 0; i < ids.Length; i++)
    {
        var id = ids[i];
        if (!freq.TryAdd(id, 1)) freq[id]++;

        if (i % 10 == 0 || i == ids.Length - 1)
        {
            ctx.UpdateTarget(BuildFrame(i + 1));
            Thread.Sleep(50);
        }
    }
});

var day = new Day01();
AnsiConsole.MarkupLine($"[green]Part 1:[/] {day.Part1(input)}");
AnsiConsole.MarkupLine($"[red]Part 2:[/] {day.Part2(input)}");
return;

IRenderable BuildFrame(int processed)
{
    var chart = new BarChart()
        .Label("[bold underline]Most Common IDs[/]")
        .WithMaxValue(max);

    var top = freq
        .OrderByDescending(x => x.Value)
        .ThenBy(x => int.Parse(x.Key))
        .Take(20)
        .ToList();
    
    for (var i = 0; i < top.Count; i++)
    {
        var color = i switch
        {
            0 => Color.Gold1,
            1 => Color.Silver,
            2 => Color.RosyBrown,
            _ => Color.Grey
        };

        chart.AddItem(top[i].Key, top[i].Value, color);
    }

    var mostCommon = freq.OrderByDescending(x => x.Value).Take(3).ToList();
    var leastCommon = freq.OrderBy(x => x.Value).Take(3).ToList();

    return new Rows(
        chart,
        new Markup($"[grey]{processed}/{ids.Length} IDs[/]"),
        new Markup($"[green]Most common:[/]  {Describe(mostCommon)}"),
        new Markup($"[red]Least common:[/] {Describe(leastCommon)}")
    );
}

static string Describe(List<KeyValuePair<string, int>> entries) =>
    entries.Count < 3
        ? "-"
        : $"{string.Join(" × ", entries.Select(x => x.Key))} = {entries.Aggregate(1L, (acc, x) => acc * long.Parse(x.Key))}";
