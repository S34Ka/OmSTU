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

        long maxN = long.Parse(tokens[0]);

        Console.WriteLine($"{_4(maxN)}");
    }

    static long _4(long maxN)
    {
        long count = 0;
        long divisor = 1;

        while (divisor <= maxN)
        {
            count += maxN / divisor;
            divisor = 2 * divisor + 1;
        }

        return count;
    }
}
