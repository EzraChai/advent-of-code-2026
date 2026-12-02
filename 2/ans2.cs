namespace advent_of_code_2026._2;

public static class AnsB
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
        char[] seq2 = { 'r', 'v', 'b', 'g', 'y', 'o' };

        var newChars = new char[chars.Length];
        var num = 0;
        for (int i = 0; i < seq2.Length; i++)
        {
            for (int j = 0; j < chars.Length; j++)
            {
                if (seq2[i] == chars[j])
                {
                    newChars[num++] = seq2[i];
                }
            }
        }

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
            if (seq[pointerSeq] == newChars[pointerChar])
            {
                pointerChar++;
                if (pointerChar == newChars.Length)
                {
                    break;
                }
            }

        }

        Console.WriteLine("sum=" + sum);
        return false;
    }
}
