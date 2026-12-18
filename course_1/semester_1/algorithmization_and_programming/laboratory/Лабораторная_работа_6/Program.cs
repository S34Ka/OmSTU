using System;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1(long[,] a, long[,] b)
        {
            int n = a.GetLength(0);
            long[,] c = new long[n, n];

            for (int i = 0; i < n; ++i)
            {
                for (int j = 0; j < n; ++j)
                {
                    long sum = 0;

                    for (int k = 0; k < n; ++k)
                    {
                        sum += a[i, k] * b[k, j];
                    }

                    c[i, j] = sum;
                }
            }

            Console.WriteLine("Произведение матриц:");

            for (int i = 0; i < n; ++i)
            {
                for (int j = 0; j < n; ++j)
                {
                    Console.Write($"{c[i, j]} ");
                }

                Console.WriteLine();
            }
        }

        static void _2(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int maxRow = 0;
            double max = matrix[0, 0];

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    if (matrix[i, j] > max)
                    {
                        max = matrix[i, j];
                        maxRow = i;
                    }
                }
            }

            for (int i = 0; i < rows; ++i)
            {
                if (i != maxRow)
                {
                    for (int j = 0; j < cols; ++j)
                    {
                        matrix[i, j] -= matrix[maxRow, j];
                    }
                }
            }

            Console.WriteLine($"Строка с наибольшим элементом: {maxRow + 1}");

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    Console.Write($"{matrix[i, j]:F2} ");
                }

                Console.WriteLine();
            }
        }

        static void _3(double[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool found = false;

            for (int j = 0; j < cols; ++j)
            {
                bool increasing = true;

                for (int i = 1; i < rows; ++i)
                {
                    if (matrix[i, j] <= matrix[i - 1, j])
                    {
                        increasing = false;
                        break;
                    }
                }

                if (increasing)
                {
                    Console.WriteLine($"Номер столбца с возрастающей последовательностью: {j + 1}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Таких столбцов нет");
            }
        }

        static void _4(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            double[] b = new double[n * (n - 1) / 2];
            int count = 0;

            for (int i = 1; i < n; ++i)
            {
                for (int j = 0; j < i; ++j)
                {
                    b[count] = matrix[i, j];
                    ++count;
                }
            }

            Console.Write("Последовательность b: ");

            for (int i = 0; i < count; ++i)
            {
                Console.Write($"{b[i]} ");
            }

            Console.WriteLine();

            if (count < 3)
            {
                Console.WriteLine("Элементов меньше трех");
                return;
            }

            for (int k = 0; k < 3; ++k)
            {
                int min = k;

                for (int i = k + 1; i < count; ++i)
                {
                    if (b[i] < b[min])
                    {
                        min = i;
                    }
                }

                double temp = b[k];
                b[k] = b[min];
                b[min] = temp;

                Console.WriteLine($"{k + 1}-й наименьший элемент: {b[k]}");
            }
        }

        static void _5(long[,] matrix)
        {
            int n = matrix.GetLength(0);
            int row = n / 2;
            int col = n / 2;
            int[] dRow = { 0, -1, 0, 1 };
            int[] dCol = { 1, 0, -1, 0 };
            int direction = 0;
            int length = 1;
            int printed = 1;

            Console.Write($"{matrix[row, col]} ");

            while (printed < n * n)
            {
                for (int repeat = 0; repeat < 2; ++repeat)
                {
                    for (int s = 0; s < length; ++s)
                    {
                        row += dRow[direction];
                        col += dCol[direction];

                        if (row >= 0 && row < n && col >= 0 && col < n)
                        {
                            Console.Write($"{matrix[row, col]} ");
                            ++printed;
                        }
                    }

                    direction = (direction + 1) % 4;

                    if (printed >= n * n)
                    {
                        break;
                    }
                }

                ++length;
            }

            Console.WriteLine();
        }

        static void _6(int n, int k)
        {
            long count = 0;

            for (int i = 0; i * k < n; ++i)
            {
                for (int j = 0; j * k < n; ++j)
                {
                    double left = Math.Max(j * k, i * k);
                    double right = Math.Min(Math.Min((j + 1) * k, n), Math.Min((i + 1) * k, n));

                    if (right > left)
                    {
                        ++count;
                    }
                }
            }

            Console.WriteLine($"Количество квадратов, пересекаемых главной диагональю: {count}");
        }

        static void _7(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            double det = 1;

            for (int i = 0; i < n; ++i)
            {
                int pivot = i;

                for (int j = i + 1; j < n; ++j)
                {
                    if (Math.Abs(matrix[j, i]) > Math.Abs(matrix[pivot, i]))
                    {
                        pivot = j;
                    }
                }

                if (Math.Abs(matrix[pivot, i]) < 1e-12)
                {
                    det = 0;
                    break;
                }

                if (pivot != i)
                {
                    for (int j = 0; j < n; ++j)
                    {
                        double temp = matrix[i, j];
                        matrix[i, j] = matrix[pivot, j];
                        matrix[pivot, j] = temp;
                    }

                    det = -det;
                }

                det *= matrix[i, i];

                for (int j = i + 1; j < n; ++j)
                {
                    double factor = matrix[j, i] / matrix[i, i];

                    for (int k = i; k < n; ++k)
                    {
                        matrix[j, k] -= factor * matrix[i, k];
                    }
                }
            }

            Console.WriteLine($"Определитель матрицы: {det}");
        }

        static void _8(double[,] a, double[] b)
        {
            int n = b.Length;

            for (int i = 0; i < n; ++i)
            {
                int pivot = i;

                for (int j = i + 1; j < n; ++j)
                {
                    if (Math.Abs(a[j, i]) > Math.Abs(a[pivot, i]))
                    {
                        pivot = j;
                    }
                }

                if (pivot != i)
                {
                    for (int j = 0; j < n; ++j)
                    {
                        double temp = a[i, j];
                        a[i, j] = a[pivot, j];
                        a[pivot, j] = temp;
                    }

                    double tempB = b[i];
                    b[i] = b[pivot];
                    b[pivot] = tempB;
                }

                for (int j = i + 1; j < n; ++j)
                {
                    double factor = a[j, i] / a[i, i];

                    for (int k = i; k < n; ++k)
                    {
                        a[j, k] -= factor * a[i, k];
                    }

                    b[j] -= factor * b[i];
                }
            }

            double[] x = new double[n];

            for (int i = n - 1; i >= 0; --i)
            {
                double sum = b[i];

                for (int j = i + 1; j < n; ++j)
                {
                    sum -= a[i, j] * x[j];
                }

                x[i] = sum / a[i, i];
            }

            Console.WriteLine("Решение системы:");

            for (int i = 0; i < n; ++i)
            {
                Console.WriteLine($"x{i + 1} = {x[i]:F4}");
            }
        }

        static void Main(string[] args)
        {
            //
        }
    }
}
