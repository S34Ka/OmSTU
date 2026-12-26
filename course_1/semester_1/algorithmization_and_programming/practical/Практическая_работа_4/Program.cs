using System;

class Program
{
    static void Main() {
        //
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
