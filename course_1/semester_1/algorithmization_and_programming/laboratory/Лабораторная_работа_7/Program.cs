using System;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1(long[][] a)
        {
            for (int i = 0; i < a.Length; ++i)
            {
                long sum = 0;

                for (int j = 0; j < a[i].Length; ++j)
                {
                    sum += a[i][j];
                }

                Console.WriteLine($"Сумма элементов строки {i}: {sum}");
            }
        }

        static void _2(long[][] a)
        {
            int best = -1;
            int bestLength = -1;

            for (int i = 0; i < a.Length; ++i)
            {
                bool hasPositive = false;

                for (int j = 0; j < a[i].Length; ++j)
                {
                    if (a[i][j] > 0)
                    {
                        hasPositive = true;
                        break;
                    }
                }

                if (hasPositive && a[i].Length > bestLength)
                {
                    bestLength = a[i].Length;
                    best = i;
                }
            }

            if (best >= 0)
            {
                Console.WriteLine($"Номер самой длинной строки с положительным элементом: {best}");
            }
            else
            {
                Console.WriteLine("Таких строк нет");
            }
        }

        static void _3(long[][] a)
        {
            for (int i = 0; i < a.Length; ++i)
            {
                if (a[i].Length == 0)
                {
                    Console.WriteLine($"Строка {i}: EMPTY");
                    continue;
                }

                long max = a[i][0];

                for (int j = 1; j < a[i].Length; ++j)
                {
                    if (a[i][j] > max)
                    {
                        max = a[i][j];
                    }
                }

                Console.WriteLine($"Строка {i}: максимальный элемент {max}");
            }
        }

        static void _4(long[][] a)
        {
            for (int i = 0; i < a.Length; ++i)
            {
                for (int left = 0, right = a[i].Length - 1; left < right; ++left, --right)
                {
                    long temp = a[i][left];
                    a[i][left] = a[i][right];
                    a[i][right] = temp;
                }
            }

            for (int i = 0; i < a.Length; ++i)
            {
                for (int j = 0; j < a[i].Length; ++j)
                {
                    Console.Write($"{a[i][j]} ");
                }

                Console.WriteLine();
            }
        }

        static void _5(int n)
        {
            long[][] a = new long[n][];

            for (int i = 0; i < n; ++i)
            {
                a[i] = new long[i + 1];

                for (int j = 0; j < a[i].Length; ++j)
                {
                    a[i][j] = i + j;
                }
            }

            for (int i = 0; i < n; ++i)
            {
                for (int j = 0; j < a[i].Length; ++j)
                {
                    Console.Write($"{a[i][j]} ");
                }

                Console.WriteLine();
            }
        }

        static void _6(long[][] a)
        {
            Console.Write("Введите индекс k: ");
            int k = Convert.ToInt32(Console.ReadLine());
            bool found = false;

            for (int i = 0; i < a.Length; ++i)
            {
                if (k >= 0 && k < a[i].Length)
                {
                    Console.WriteLine($"Индекс строки: {i}, значение элемента: {a[i][k]}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Элементов с таким индексом нет");
            }
        }

        static void _7(long[][] a)
        {
            int best = -1;
            double bestAverage = 0;

            for (int i = 0; i < a.Length; ++i)
            {
                if (a[i].Length == 0)
                {
                    continue;
                }

                double sum = 0;

                for (int j = 0; j < a[i].Length; ++j)
                {
                    sum += a[i][j];
                }

                double average = sum / a[i].Length;

                if (best < 0 || average > bestAverage)
                {
                    bestAverage = average;
                    best = i;
                }
            }

            if (best >= 0)
            {
                Console.WriteLine($"Номер строки с наибольшим средним: {best}, среднее арифметическое: {bestAverage:F2}");
            }
            else
            {
                Console.WriteLine(-1);
            }
        }

        static void _8(long[][] a)
        {
            int best = -1;
            long bestCount = 0;

            for (int i = 0; i < a.Length; ++i)
            {
                long maxEqual = 0;

                for (int j = 0; j < a[i].Length; ++j)
                {
                    long count = 0;

                    for (int k = 0; k < a[i].Length; ++k)
                    {
                        if (a[i][k] == a[i][j])
                        {
                            ++count;
                        }
                    }

                    if (count > maxEqual)
                    {
                        maxEqual = count;
                    }
                }

                if (maxEqual >= bestCount)
                {
                    bestCount = maxEqual;
                    best = i;
                }
            }

            Console.WriteLine($"Номер последней строки с максимальным количеством одинаковых элементов: {best}");
        }

        static void _9(long[][] a, long[][] b)
        {
            long[][] c = new long[a.Length + b.Length][];
            int index = 0;
            int i = 0;
            int j = 0;

            while (i < a.Length || j < b.Length)
            {
                if (i < a.Length)
                {
                    c[index] = a[i];
                    ++index;
                    ++i;
                }

                if (j < b.Length)
                {
                    c[index] = b[j];
                    ++index;
                    ++j;
                }
            }

            for (int row = 0; row < c.Length; ++row)
            {
                for (int col = 0; col < c[row].Length; ++col)
                {
                    Console.Write($"{c[row][col]} ");
                }

                Console.WriteLine();
            }
        }

        static void Main(string[] args)
        {
            //
        }
    }
}
