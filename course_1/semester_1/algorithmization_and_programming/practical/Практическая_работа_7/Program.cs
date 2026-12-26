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

        Console.WriteLine($"{_7(tokens)}");
    }

    static string _7(string[] tokens)
    {
        int n = int.Parse(tokens[0]);
        string[] types = new string[n];
        string[] args = new string[n];
        int p = 1;

        for (int i = 0; i < n; ++i)
        {
            types[i] = tokens[p];
            ++p;
            args[i] = tokens[p];
            ++p;
        }

        long result = long.Parse(tokens[p]);
        long[] primes = new long[] { 1000000007L, 1000000009L, 998244353L };
        long[] coefficients = new long[3];
        long[] constants = new long[3];

        for (int k = 0; k < 3; ++k)
        {
            long mod = primes[k];
            long a = 1;
            long b = 0;

            for (int i = 0; i < n; ++i)
            {
                if (types[i] == "*")
                {
                    long v = _7(long.Parse(args[i]), mod);
                    a = _7(a, v, mod);
                    b = _7(b, v, mod);
                }
                else if (types[i] == "+")
                {
                    if (args[i] == "x")
                    {
                        a = (a + 1) % mod;
                    }
                    else
                    {
                        b = (b + _7(long.Parse(args[i]), mod)) % mod;
                    }
                }
                else if (types[i] == "-")
                {
                    if (args[i] == "x")
                    {
                        a = (a - 1 + mod) % mod;
                    }
                    else
                    {
                        b = (b - _7(long.Parse(args[i]), mod) + mod) % mod;
                    }
                }
            }

            coefficients[k] = a;
            constants[k] = b;
        }

        int first = -1;
        int second = -1;

        for (int k = 0; k < 3; ++k)
        {
            if (coefficients[k] == 0)
            {
                continue;
            }

            if (first == -1)
            {
                first = k;
            }
            else
            {
                second = k;
                break;
            }
        }

        long p1 = primes[first];
        long p2 = primes[second];
        long r1 = _7((_7(result, p1) - constants[first] + p1) % p1, _7(coefficients[first], p1 - 2, p1, true), p1);
        long r2 = _7((_7(result, p2) - constants[second] + p2) % p2, _7(coefficients[second], p2 - 2, p2, true), p2);
        long difference = (r2 - r1) % p2;

        if (difference < 0)
        {
            difference += p2;
        }

        long inverse = _7(p1 % p2, p2 - 2, p2, true);
        long multiplier = _7(difference, inverse, p2);
        long product = p1 * p2;
        long answer = r1 + p1 * multiplier;

        if (answer > product / 2)
        {
            answer -= product;
        }

        return $"{answer}";
    }

    static long _7(long value, long mod)
    {
        value %= mod;

        if (value < 0)
        {
            value += mod;
        }

        return value;
    }

    static long _7(long a, long b, long mod)
    {
        return a * b % mod;
    }

    static long _7(long a, long exponent, long mod, bool power)
    {
        long result = 1 % mod;
        a = _7(a, mod);

        while (exponent > 0)
        {
            if ((exponent & 1) == 1)
            {
                result = _7(result, a, mod);
            }

            a = _7(a, a, mod);
            exponent >>= 1;
        }

        return result;
    }
}
