namespace advent_of_code_2026._3;

public static class Ans
{
    public static bool Run()
    {
        var lines = File.ReadAllLines("./3/input.txt");
        var letters = lines.Select(line => line.ToCharArray()).ToArray();
        return Solve(letters);
    }

    //obbvb
    private static bool Solve(char[][] chars)
    {
        int sumSquare = 0;
        for (int i = 0; i < chars.Length; i++)
        {
            for (int j = 0; j < chars[i].Length; j++)
            {
                if (chars[i][j] == '#')
                {
                    for (int k = 1; k < Math.Min(chars[i].Length, chars[j].Length); k++)
                    {
                        if (chars[i].Length > i + k && chars[j].Length > j + k && chars[i + k][j + k] == '#' && chars[i + k][j] == '#' && chars[i][j + k] == '#')
                        {
                            sumSquare++;
                        }
                    }
                }
            }
        }
        Console.Write(sumSquare);
        return false;
    }
}
