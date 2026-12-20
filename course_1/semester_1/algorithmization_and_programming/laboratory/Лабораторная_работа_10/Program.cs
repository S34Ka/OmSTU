using System;

namespace ConsoleApp
{
    internal class Program
    {
        static int _1(int a, int b)
        {
            return a + b;
        }

        static bool _2(int number)
        {
            return number % 2 == 0;
        }

        static string _3(params string[] parts)
        {
            string result = "";

            for (int i = 0; i < parts.Length; ++i)
            {
                result += parts[i];
            }

            return result;
        }

        static void _4(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        static int _5(int a, int b, out int remainder)
        {
            remainder = a % b;
            return a / b;
        }

        static long _6(params long[] numbers)
        {
            long sum = 0;

            for (int i = 0; i < numbers.Length; ++i)
            {
                sum += numbers[i];
            }

            return sum;
        }

        static double _7(double a, double b, char operation)
        {
            switch (operation)
            {
                case '+':
                    return a + b;
                case '-':
                    return a - b;
                case '*':
                    return a * b;
                case '/':
                    return a / b;
                default:
                    return 0;
            }
        }

        static long _8(int n)
        {
            if (n <= 1)
            {
                return 1;
            }

            return n * _8(n - 1);
        }

        static long _8Iterative(int n)
        {
            long result = 1;

            for (int i = 2; i <= n; ++i)
            {
                result *= i;
            }

            return result;
        }

        static int _9(string text)
        {
            string vowels = "аеёиоуыэюяaeiouy";
            int count = 0;

            for (int i = 0; i < text.Length; ++i)
            {
                if (vowels.IndexOf(char.ToLowerInvariant(text[i])) >= 0)
                {
                    ++count;
                }
            }

            return count;
        }

        static int _10(string text, string substring)
        {
            if (substring.Length == 0)
            {
                return 0;
            }

            for (int i = 0; i + substring.Length <= text.Length; ++i)
            {
                bool match = true;

                for (int j = 0; j < substring.Length; ++j)
                {
                    if (text[i + j] != substring[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                {
                    return i;
                }
            }

            return -1;
        }

        static string _11(string sentence)
        {
            string[] words = sentence.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string result = "";

            for (int i = words.Length - 1; i >= 0; --i)
            {
                result += words[i];

                if (i > 0)
                {
                    result += " ";
                }
            }

            return result;
        }

        static long _12(int n)
        {
            if (n <= 1)
            {
                return 1;
            }

            return _12(n - 1) + _12(n - 2);
        }

        static long _12Iterative(int n)
        {
            if (n <= 1)
            {
                return 1;
            }

            long previous = 1;
            long current = 1;

            for (int i = 2; i <= n; ++i)
            {
                long next = previous + current;
                previous = current;
                current = next;
            }

            return current;
        }

        static long[] _13(long[] numbers)
        {
            long[] unique = new long[numbers.Length];
            int count = 0;

            for (int i = 0; i < numbers.Length; ++i)
            {
                bool exists = false;

                for (int j = 0; j < count; ++j)
                {
                    if (unique[j] == numbers[i])
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    unique[count] = numbers[i];
                    ++count;
                }
            }

            long[] result = new long[count];

            for (int i = 0; i < count; ++i)
            {
                result[i] = unique[i];
            }

            return result;
        }

        static string _14(string[] lines)
        {
            if (lines.Length == 0)
            {
                return "";
            }

            string prefix = lines[0];

            for (int i = 1; i < lines.Length; ++i)
            {
                int length = 0;

                while (length < prefix.Length && length < lines[i].Length && prefix[length] == lines[i][length])
                {
                    ++length;
                }

                prefix = prefix.Substring(0, length);

                if (prefix.Length == 0)
                {
                    break;
                }
            }

            return prefix;
        }

        static bool _15(string first, string second)
        {
            if (first.Length != second.Length)
            {
                return false;
            }

            int[] counts = new int[char.MaxValue + 1];

            for (int i = 0; i < first.Length; ++i)
            {
                ++counts[char.ToLowerInvariant(first[i])];
                --counts[char.ToLowerInvariant(second[i])];
            }

            for (int i = 0; i < counts.Length; ++i)
            {
                if (counts[i] != 0)
                {
                    return false;
                }
            }

            return true;
        }

        static long _16(long n)
        {
            if (n < 10)
            {
                return n;
            }

            return n % 10 + _16(n / 10);
        }

        static void Main(string[] args)
        {
            //
        }
    }
}
