namespace advent_of_code_2026._2;

public static class Ans
{
    public static bool Run()
    {
        var lines = File.ReadAllLines("./2/input.txt");
        var letters = lines[0].ToCharArray();
        return Solve(letters);
    }

    //obbvb
    private static bool Solve(char[] chars)
    {
        // roygbv
        char[] seq = { 'r', 'o', 'y', 'g', 'b', 'v' };
        int pointerSeq = 0;
        int sum = 0;
        int pointerChar = 0;
        while (true)
        {
            sum++;
            pointerSeq++;
            if (pointerSeq == seq.Length)
            {
                pointerSeq = 0;
            }
            if (seq[pointerSeq] == chars[pointerChar])
            {
                pointerChar++;
                if (pointerChar == chars.Length)
                {
                    break;
                }
            }

        }

        Console.WriteLine("sum=" + sum);
        return false;
    }
}
