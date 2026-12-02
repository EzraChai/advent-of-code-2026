namespace advent_of_code_2026._1;

public static class Ans
{
    public static bool Run()
    {
        var lines = File.ReadAllLines("./1/input.txt");
        var numbers = lines.Select(int.Parse).ToArray();
        return Solve(numbers);
    }

    private static bool Solve(int[] lines)
    {
        var counter = new Dictionary<int, int>();

        foreach (var line in lines)
        {
            counter[line] = counter.GetValueOrDefault(line) + 1;
        }

        var top3 = counter
            // .OrderByDescending(x => x.Value)
            .OrderBy(x => x.Value)
            .Take(3);

        int mul = 1;
        foreach (var (key, count) in top3)
        {
            Console.WriteLine($"{key}: {count}");
            mul *= key;
        }
        Console.WriteLine($"Ans: {mul}");
        return false;
    }
}
