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

        long[] values = new long[9];

        for (int i = 0; i < 9; ++i)
        {
            values[i] = long.Parse(tokens[i]);
        }

        Console.WriteLine($"{_5(values)}");
    }

    static long _5(long[] values)
    {
        long x = values[0];
        long y = values[1];
        long l = values[2];
        long c1 = values[3];
        long c2 = values[4];
        long c3 = values[5];
        long c4 = values[6];
        long c5 = values[7];
        long c6 = values[8];

        long perimeter = 2 * (x + y);
        long maxSide = Math.Max(x, y);
        long maxReuse = Math.Min(l, maxSide);
        long best = long.MaxValue;

        for (long reuse = 0; reuse <= maxReuse; ++reuse)
        {
            long dismantled = l - reuse;
            long maxSalvaged = Math.Min(dismantled, perimeter - reuse);

            for (long salvaged = 0; salvaged <= maxSalvaged; ++salvaged)
            {
                long disposed = dismantled - salvaged;
                long newWalls = perimeter - reuse - salvaged;

                long cost = reuse * c1 + dismantled * c2 + salvaged * c3 + disposed * c6 + newWalls * (c4 + c5);

                if (cost < best)
                {
                    best = cost;
                }
            }
        }

        return best;
    }
}
