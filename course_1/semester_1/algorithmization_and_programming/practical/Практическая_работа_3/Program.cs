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

        Console.WriteLine($"{_3(n)}");
    }

    static long _3(long n)
    {
        long power = 1;

        while ((power << 1) <= n)
        {
            power <<= 1;
        }

        long rest = n - power;
        long opposite = power - rest;

        return Math.Min(rest, opposite);
    }
}
