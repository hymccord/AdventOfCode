namespace AdventOfCode.Solutions.Year2026;

internal class Day05 : ASolution
{
    public Day05() : base(05, 2026, "Rhythmic Factory", true)
    { }

    protected override object SolvePartOne()
    {
        var actions = ParseActions(Input);

        HashSet<long> roots = [0];
        for (int i = 1; i < 4; i++)
        {
            roots = AttainableNumbers(roots, actions);
        }

        return roots.Sum();
    }

    protected override object SolvePartTwo()
    {
        var actions = ParseActions(Input);

        HashSet<long> roots = [0];
        while (true)
        {
            var newRoots = AttainableNumbers(roots, actions);

            if (newRoots.Count == roots.Count)
            {
                break;
            }

            roots = newRoots;
        }

        return roots.Sum();
    }

    private HashSet<long> AttainableNumbers(HashSet<long> roots, List<Func<long, long>> actions)
    {
        HashSet<long> newRoots = [];
        foreach (var number in roots)
        {
            foreach (var action in actions)
            {
                var result = action(number);
                if (result < 10000)
                {
                    newRoots.Add(action(number));
                }
            }
        }

        return [..roots, ..newRoots];
    }

    private List<Func<long, long>> ParseActions(string input)
    {
        var buttons = input.Split(' ').ToArray();
        var result = new List<Func<long, long>>();

        foreach (var button in buttons.Select(s => s[1..^1]))
        {
            Func<long, long> func = button switch
            {
                "oct" => Oct,
                "bksp" => Backspace,
                _ when button[0] == '*' => (i) => Mult(i, button[1] - '0'),
                _ when button[0] == '/' => (i) => Div(i, button[1] - '0'),
                _ when button.Split("->") is [var l, var r] => (i) => Replace(i, l, r),
                _ => (i) => Append(i, button[0] - '0')
            };

            result.Add(func);
        }

        return result;
    }

    protected override IEnumerable<ExampleInput> LoadExampleInput()
    {
        return [
            new ("""
                [9] [*9] [/2] [1->9] [oct] [bksp]
                """, partOne: 4268, partTwo: 35332647)
            ];
    }

    private static long Append(long input, long digit)
        => input * 10 + digit;

    private static long Mult(long input, long digit)
        => input * digit;

    private static long Div(long input, long digit)
        => input / digit;

    private static long Replace(long input, string oldChar, string newChar)
        => long.Parse($"{input}".Replace(oldChar, newChar));

    private static long Oct(long input)
        => long.Parse(Convert.ToString(input, 8));

    private static long Backspace(long input)
        => input / 10;
}
