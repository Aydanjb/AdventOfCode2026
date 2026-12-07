using Solutions.common;

namespace Solutions;

public class Day02 : IDay
{
    // Part 1:
    // Input: string

    // position: r
    // next waypoint: o
    //  r  o  y  g  b  v
    // [6, 1, 2, 3, 4, 5]
    // current distance traveled: 1

    // position: o
    // next waypoint: b
    //  r  o  y  g  b  v
    // [5, 6, 1, 2, 3, 4]
    // current distance traveled: 1 + 3

    // position: b
    // next waypoint: b
    //  r  o  y  g  b  v
    // [2, 3, 4, 5, 6, 1]
    // current distance traveled: 1 + 3 + 6

    // position: b
    // next waypoint: v
    //  r  o  y  g  b  v
    // [2, 3, 4, 5, 6, 1]
    // current distance traveled: 1 + 3 + 6 + 1

    // position: v
    // next waypoint: b
    //  r  o  y  g  b  v
    // [1, 2, 3, 4, 5, 6]
    // current distance traveled: 1 + 3 + 6 + 1 + 5 = 16

    // CYCLIC ARRAY
    // Each character shifts array by x
    private const string Colors = "roygbv";

    public string Part1(string input)
    {
        return Walk(input).ToString();
    }


    // SORT INPUT STRING WITH THIS CUSTOM ORDER:
    // R -> V -> B -> G -> Y -> O
    public string Part2(string input)
    {
        var chars = input.ToCharArray();
        const string priority = "rvbgyo";
        Array.Sort(chars, (a, b) =>
        {
            var rankA = priority.IndexOf(a);
            var rankB = priority.IndexOf(b);
            return rankA.CompareTo(rankB);
        });

        return Walk(new string(chars)).ToString();
    }

    private static int Walk(string route)
    {
        CyclicArray distances = new([6, 1, 2, 3, 4, 5]);
        var n = route.Length;
        var sum = 0;
        for (var i = 0; i < n; i++)
        {
            var index = Colors.IndexOf(route[i]);
            sum += distances[index];
            distances.Rotate(distances[index]);
        }

        return sum;
    }
}