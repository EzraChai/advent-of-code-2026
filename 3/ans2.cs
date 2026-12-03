namespace advent_of_code_2026._3;

public static class AnsB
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
                    // var deg = 0;
                    for (var deg = 0; deg < Math.Min(chars[i].Length, chars[j].Length) - 1; deg++)
                    {
                        // i=0 j=1 deg=1 k=3
                        for (int k = 1; k < Math.Min(chars[i].Length, chars[j].Length); k++)
                        {
                            if (chars[i].Length > j + k && chars.Length > i + k + deg && chars.Length > i + deg && 0 <= j + k - deg && 0 <= j - deg)
                            {
                                if (chars[i + deg][j + k] == '#')
                                {
                                    if (chars[i + k + deg][j + k - deg] == '#')
                                    {
                                        if (chars[i + k][j - deg] == '#')
                                        {
                                            sumSquare++;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        Console.Write(sumSquare);
        return false;
    }
}
