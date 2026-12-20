using System;

namespace ConsoleApp
{
    internal class Program
    {
        static long _1(long n)
        {
            if (n < 0)
            {
                return -1;
            }

            if (n <= 1)
            {
                return 1;
            }

            return n * _1(n - 1);
        }

        static long _2(int n)
        {
            if (n <= 1)
            {
                return 0;
            }

            if (n == 2)
            {
                return 1;
            }

            return _2(n - 1) + _2(n - 2);
        }

        static string _3(string text)
        {
            if (text.Length <= 1)
            {
                return text;
            }

            return _3(text.Substring(1)) + text[0];
        }

        static long _4(long[] coins, long sum)
        {
            return _4(coins, sum, 0);
        }

        static long _4(long[] coins, long sum, int index)
        {
            if (sum == 0)
            {
                return 1;
            }

            if (sum < 0 || index >= coins.Length)
            {
                return 0;
            }

            return _4(coins, sum - coins[index], index) + _4(coins, sum, index + 1);
        }

        static long _5(long n)
        {
            if (n < 0)
            {
                return _5(-n);
            }

            if (n < 10)
            {
                return n;
            }

            return n % 10 + _5(n / 10);
        }

        static string _6(long n)
        {
            if (n == 0)
            {
                return "0";
            }

            if (n == 1)
            {
                return "1";
            }

            return _6(n / 2) + (n % 2);
        }

        static long _7(long a, long b)
        {
            if (a < 0)
            {
                a = -a;
            }

            if (b < 0)
            {
                b = -b;
            }

            if (b == 0)
            {
                return a;
            }

            return _7(b, a % b);
        }

        static int _8(long[] array, long target)
        {
            return _8(array, target, 0, array.Length - 1);
        }

        static int _8(long[] array, long target, int left, int right)
        {
            if (left > right)
            {
                return -1;
            }

            int middle = (left + right) / 2;

            if (array[middle] == target)
            {
                return middle;
            }

            if (target < array[middle])
            {
                return _8(array, target, left, middle - 1);
            }

            return _8(array, target, middle + 1, right);
        }

        static long[][] _9(long[] numbers)
        {
            return _9(numbers, 0);
        }

        static long[][] _9(long[] numbers, int index)
        {
            if (index == numbers.Length)
            {
                return new long[][] { new long[0] };
            }

            long[][] previous = _9(numbers, index + 1);
            long[][] result = new long[previous.Length * 2][];

            for (int i = 0; i < previous.Length; ++i)
            {
                result[i * 2] = previous[i];

                long[] extended = new long[previous[i].Length + 1];

                for (int j = 0; j < previous[i].Length; ++j)
                {
                    extended[j] = previous[i][j];
                }

                extended[previous[i].Length] = numbers[index];
                result[i * 2 + 1] = extended;
            }

            return result;
        }

        static void Main(string[] args)
        {
            //
        }
    }
}
