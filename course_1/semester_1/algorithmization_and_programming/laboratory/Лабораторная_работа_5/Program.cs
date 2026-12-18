using System;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1(long[] x, long m)
        {
            long[] y = new long[x.Length];
            int count = 0;

            for (int i = 0; i < x.Length; ++i)
            {
                if (Math.Abs(x[i]) <= m) { continue; }
                y[count] = x[i];
                ++count;
            }

            Console.WriteLine($"M = {m}");

            Console.Write("X: ");
            for (int i = 0; i < x.Length; ++i)
            {
                Console.Write($"{x[i]} ");
            }
            Console.WriteLine();

            Console.Write("Y: ");
            for (int i = 0; i < count; ++i)
            {
                Console.Write($"{y[i]} ");
            }
            Console.WriteLine();
        }

        static void _2(long[] numbers)
        {
            long negatives = 0;
            long currentRun = 0;
            long maxRun = 0;

            for (int i = 0; i < numbers.Length; ++i)
            {
                if (numbers[i] >= 0)
                {
                    currentRun = 0;
                    continue;
                }

                ++negatives;
                ++currentRun;

                if (currentRun > maxRun)
                {
                    maxRun = currentRun;
                }
            }

            Console.WriteLine($"Количество отрицательных чисел: {negatives}");
            Console.WriteLine($"Максимальное число подряд идущих отрицательных: {maxRun}");
        }

        static void _3(long[] numbers)
        {
            long max = numbers[0];
            long count = 0;

            foreach (long number in numbers)
            {
                if (number == max) { ++count; }
                if (number > max)
                {
                    max = number;
                    count = 1;
                }
            }

            Console.WriteLine($"Наибольшее число: {max}");
            Console.WriteLine($"Количество чисел с наибольшим значением: {count}");
        }

        static void _4(double[] prices, double x)
        {
            for (int i = 0; i < prices.Length; ++i)
            {
                if (prices[i] < x)
                {
                    prices[i] *= 0.97;
                }
                else
                {
                    prices[i] *= 0.95;
                }
            }

            double min = prices[0];
            double max = prices[0];

            Console.Write("Цены после изменения: ");
            for (int i = 0; i < prices.Length; ++i)
            {
                Console.Write($"{prices[i]} ");

                if (prices[i] < min)
                {
                    min = prices[i];
                }

                if (prices[i] > max)
                {
                    max = prices[i];
                }
            }
            Console.WriteLine();

            Console.WriteLine($"Минимальная цена: {min}");
            Console.WriteLine($"Максимальная цена: {max}");
        }

        static void _5(long[] numbers)
        {
            int n = numbers.Length;
            long max = numbers[0];

            foreach (long number in numbers)
            {
                if (number > max)
                {
                    max = number;
                }
            }

            Console.WriteLine($"Максимальный элемент: {max}");

            Console.Write("Массив в обратном порядке: ");
            for (int i = n - 1; i >= 0; --i)
            {
                Console.Write($"{numbers[i]} ");
            }
            Console.WriteLine();
        }

        static void _6(long[] d)
        {
            long sum = 0;

            for (int i = 1; i < d.Length; i += 2)
            {
                sum += d[i];
            }

            Console.Write("Массив D: ");
            for (int i = 0; i < d.Length; ++i)
            {
                Console.Write($"{d[i]} ");
            }
            Console.WriteLine();

            Console.WriteLine($"Сумма элементов с нечетными индексами: {sum}");
        }

        static void _7(long[] numbers)
        {
            bool found = false;

            for (int i = 0; i < numbers.Length; ++i)
            {
                bool alreadyChecked = false;

                for (int j = 0; j < i; ++j)
                {
                    if (numbers[j] == numbers[i])
                    {
                        alreadyChecked = true;
                        break;
                    }
                }

                if (alreadyChecked)
                {
                    continue;
                }

                int count = 0;

                for (int j = 0; j < numbers.Length; ++j)
                {
                    if (numbers[j] == numbers[i])
                    {
                        ++count;
                    }
                }

                if (count > 1)
                {
                    Console.WriteLine($"Повторяющееся значение: {numbers[i]}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Повторяющихся элементов нет");
            }
        }

        static void _8()
        {
            int[,] matrix = new int[3, 4]
            {
                { 2, -5, 7, 3 },
                { -4, 6, 1, 8 },
                { 9, -2, 5, 4 }
            };

            long product = 1;
            bool hasPositive = false;

            for (int i = 0; i < 3; ++i)
            {
                for (int j = 0; j < 4; ++j)
                {
                    if (matrix[i, j] > 0)
                    {
                        product *= matrix[i, j];
                        hasPositive = true;
                    }
                }
            }

            if (hasPositive)
            {
                Console.WriteLine($"Произведение положительных элементов: {product}");
            }
            else
            {
                Console.WriteLine("Положительных элементов нет");
            }

            for (int i = 0; i < 3; ++i)
            {
                int max = matrix[i, 0];

                for (int j = 1; j < 4; ++j)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                    }
                }

                Console.WriteLine($"Максимальный элемент в строке {i + 1}: {max}");
            }
        }

        static void _9(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool found = false;

            for (int i = 0; i < rows; ++i)
            {
                bool flag = true;
                for (int j = 0; j < cols - 1; ++j)
                {
                    if (matrix[i, j] - matrix[i, j + 1] <= 0)
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag == true) 
                {
                    Console.WriteLine(i);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Таких строк нет");
            }
        }

        static void _10(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool found = false;

            for (int i = 0; i < rows; ++i)
            {
                for (int j = i + 1; j < rows; ++j)
                {
                    bool[] used = new bool[cols];
                    bool same = true;

                    for (int a = 0; a < cols; ++a)
                    {
                        bool matched = false;

                        for (int b = 0; b < cols; ++b)
                        {
                            if (!used[b] && matrix[i, a] == matrix[j, b])
                            {
                                used[b] = true;
                                matched = true;
                                break;
                            }
                        }

                        if (!matched)
                        {
                            same = false;
                            break;
                        }
                    }

                    if (same)
                    {
                        Console.WriteLine($"Пары номеров строк с одинаковыми элементами: {i + 1} и {j + 1}");
                        found = true;
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("Строк с одинаковыми элементами нет");
            }
        }

        static void _11(long[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool found = false;

            for (int j = 0; j < cols; ++j)
            {
                long sum = 0;
                long product = 1;

                for (int i = 0; i < rows; ++i)
                {
                    sum += matrix[i, j];
                    product *= matrix[i, j];
                }

                if (sum > product)
                {
                    Console.WriteLine($"Номер столбца: {j + 1}, сумма {sum} больше произведения {product}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Таких столбцов нет");
            }
        }

        static void _12(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            double sum = 0;
            long count = 0;

            for (int i = 0; i < n; ++i)
            {
                for (int j = i + 1; j < n; ++j)
                {
                    sum += matrix[i, j];
                    ++count;
                }
            }

            if (count > 0)
            {
                Console.WriteLine($"Среднее арифметическое элементов выше главной диагонали: {sum / count}");
            }
            else
            {
                Console.WriteLine("Элементов выше главной диагонали нет");
            }
        }

        static void _13(long[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool found = false;

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    bool minInRow = true;
                    bool maxInRow = true;
                    bool minInCol = true;
                    bool maxInCol = true;

                    for (int k = 0; k < cols; ++k)
                    {
                        if (k != j)
                        {
                            if (matrix[i, k] <= matrix[i, j])
                            {
                                minInRow = false;
                            }

                            if (matrix[i, k] >= matrix[i, j])
                            {
                                maxInRow = false;
                            }
                        }
                    }

                    for (int k = 0; k < rows; ++k)
                    {
                        if (k != i)
                        {
                            if (matrix[k, j] <= matrix[i, j])
                            {
                                minInCol = false;
                            }

                            if (matrix[k, j] >= matrix[i, j])
                            {
                                maxInCol = false;
                            }
                        }
                    }

                    if ((minInRow && maxInCol) || (maxInRow && minInCol))
                    {
                        Console.WriteLine($"Седловая точка: значение {matrix[i, j]}, строка {i + 1}, столбец {j + 1}");
                        found = true;
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("Седловых точек нет");
            }
        }

        static void _14(long[,] matrix)
        {
            int n = matrix.GetLength(0);

            if (n != matrix.GetLength(1))
            {
                Console.WriteLine("Матрица не является квадратной");
                return;
            }

            long target = 0;

            for (int j = 0; j < n; ++j)
            {
                target += matrix[0, j];
            }

            bool magic = true;

            for (int i = 0; i < n; ++i)
            {
                long rowSum = 0;
                long colSum = 0;

                for (int j = 0; j < n; ++j)
                {
                    rowSum += matrix[i, j];
                    colSum += matrix[j, i];
                }

                if (rowSum != target || colSum != target)
                {
                    magic = false;
                }
            }

            long mainDiagonal = 0;
            long sideDiagonal = 0;

            for (int i = 0; i < n; ++i)
            {
                mainDiagonal += matrix[i, i];
                sideDiagonal += matrix[i, n - 1 - i];
            }

            if (mainDiagonal != target || sideDiagonal != target)
            {
                magic = false;
            }

            if (magic)
            {
                Console.WriteLine($"Матрица является магическим квадратом, сумма равна {target}");
            }
            else
            {
                Console.WriteLine("Матрица не является магическим квадратом");
            }
        }

        static void _15(long[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int maxRow = 0;
            int maxCol = 0;

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    if (matrix[i, j] > matrix[maxRow, maxCol])
                    {
                        maxRow = i;
                        maxCol = j;
                    }
                }
            }

            for (int j = 0; j < cols; ++j)
            {
                long temp = matrix[0, j];
                matrix[0, j] = matrix[maxRow, j];
                matrix[maxRow, j] = temp;
            }

            for (int i = 0; i < rows; ++i)
            {
                long temp = matrix[i, 0];
                matrix[i, 0] = matrix[i, maxCol];
                matrix[i, maxCol] = temp;
            }

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    Console.Write($"{matrix[i, j]} ");
                }
                Console.WriteLine();
            }
        }

        static void _16(long[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            long[] sums = new long[cols];

            for (int j = 0; j < cols; ++j)
            {
                long sum = 0;
                long max = matrix[0, j];
                bool hasEven = false;

                for (int i = 0; i < rows; ++i)
                {
                    if (matrix[i, j] % 2 == 0)
                    {
                        sum += matrix[i, j];
                        hasEven = true;
                    }

                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                    }
                }

                if (hasEven)
                {
                    sums[j] = sum;
                }
                else
                {
                    sums[j] = max;
                }
            }

            for (int i = 0; i < cols - 1; ++i)
            {
                int best = i;

                for (int j = i + 1; j < cols; ++j)
                {
                    if (sums[j] > sums[best])
                    {
                        best = j;
                    }
                }

                if (best != i)
                {
                    long tempSum = sums[i];
                    sums[i] = sums[best];
                    sums[best] = tempSum;

                    for (int k = 0; k < rows; ++k)
                    {
                        long temp = matrix[k, i];
                        matrix[k, i] = matrix[k, best];
                        matrix[k, best] = temp;
                    }
                }
            }

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    Console.Write($"{matrix[i, j]} ");
                }
                Console.WriteLine();
            }

            Console.Write("Суммы по столбцам: ");
            for (int j = 0; j < cols; ++j)
            {
                Console.Write($"{sums[j]} ");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            //
        }
    }
}
