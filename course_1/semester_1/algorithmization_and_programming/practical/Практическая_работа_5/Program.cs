using System;

class Program
{
    static void Main() {
        //
    }

    static long _5(long x, long y, long l, long c1, long c2, long c3, long c4, long c5, long c6)
    {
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
