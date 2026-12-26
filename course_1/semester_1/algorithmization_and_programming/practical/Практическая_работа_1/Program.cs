using System;

class Program
{
    static void Main()
    {
        string[] tokens = Console.In.ReadToEnd().Split(new char[] { ' ', '\t', '\r', '\n', '\u00A0' }, StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length == 0)
        {
            return;
        }

        long n = long.Parse(tokens[0]);
        long l = long.Parse(tokens[1]);
        long w = long.Parse(tokens[2]);
        long k = long.Parse(tokens[3]);

        Console.WriteLine($"{_1(n, l, w, k)}");
    }

    static long _1(long n, long l, long w, long k)
    {
        return n * (2 * (k + l) + w * (n + 1));
    }
}
