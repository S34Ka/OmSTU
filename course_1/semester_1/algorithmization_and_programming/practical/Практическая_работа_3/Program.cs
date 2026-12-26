using System;

class Program
{
    static void Main()
    {
        //
    }

    static long _3(long n)
    {
        long power = 1;

        while (power * 2 <= n)
        {
            power *= 2;
        }

        long rest = n - power;
        long opposite = power - rest;

        return Math.Min(rest, opposite);
    }
}
