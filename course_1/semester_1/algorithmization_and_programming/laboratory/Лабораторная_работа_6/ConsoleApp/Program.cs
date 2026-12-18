using System;
using System.IO;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1()
        {
            ulong n = Convert.ToUInt64(Console.ReadLine());
            long[,] A = new long[n, n];
            long[,] B = new long[n, n];
            long[,] C = new long[n, n];

            // Инициализация матрицы А
            for (ulong i = 0; i < n; ++i)
            {
                for (ulong j = 0; j < n; ++j)
                {
                    A[i, j] = Convert.ToInt64(Console.ReadLine());
                }
            }

            // Инициализация матрицы B
            for (ulong i = 0; i < n; ++i)
            {
                for (ulong j = 0; j < n; ++j)
                {
                    B[i, j] = Convert.ToInt64(Console.ReadLine());
                }
            }

            // Произведение матриц
            for (ulong i = 0; i < n; ++i)
            {
                for (ulong j = 0; j < n; ++j)
                {
                    C[j, i] = A[i, j] * B[j, i];
                }
            }

            // Вывод
            foreach (long e in C) { Console.WriteLine(e); }

        }
        static void _2()
        {
            ulong m = Convert.ToUInt64(Console.ReadLine());
            ulong n = Convert.ToUInt64(Console.ReadLine());

            double[,] A = new double[m, n];

            // Инициализация матрицы А и поиск индекса строки максимального элемента матрицы
            double maximum = double.MinValue;
            ulong idx_str_max_elem = 0;
            for (ulong i = 0; i < m; ++i)
            {
                for (ulong j = 0; j < n; ++j)
                {
                    double value = Convert.ToDouble(Console.ReadLine());
                    A[i, j] = value;
                    if (value >= maximum)
                    {
                        maximum = value;
                        idx_str_max_elem = i;
                    }
                }
            }

            for (ulong i = 0; i < m; ++i)
            {
                if (i == idx_str_max_elem)
                {
                    continue;
                }

                for (ulong j = 0; j < n; ++j)
                {
                    A[i, j] = A[i, j] - A[idx_str_max_elem, j];
                }
            }

            Console.WriteLine(maximum);
            Console.WriteLine(idx_str_max_elem);
            foreach (double e in A) { Console.WriteLine(e); }

        }
        static void _3()
        {
            ulong m = Convert.ToUInt64(Console.ReadLine());
            ulong n = Convert.ToUInt64(Console.ReadLine());

            double[,] A = new double[m, n];

            // Инициализация матрицы А
            for (ulong i = 0; i < m; ++i)
            {
                for (ulong j = 0; j < n; ++j)
                {
                    A[i, j] = Convert.ToDouble(Console.ReadLine());
                }
            }

            // Проверка на возрастающие последовательности
            bool flag;
            for (ulong j = 0; j < n; ++j)
            {
                flag = true;
                for (ulong i = 1; i < m; ++i)
                {
                    double prev_val = A[i-1, j];
                    double curr_val = A[i, j];
                    if (curr_val <= prev_val) {
                        flag = false;
                        continue;
                    }
                }

                if (flag == true)
                {
                    Console.WriteLine(j);
                }
            }

        }
        static void _4()
        {
            ulong m = Convert.ToUInt64(Console.ReadLine());
            ulong n = Convert.ToUInt64(Console.ReadLine());

            double[,] A = new double[m, n];

            // Инициализация матрицы А
            for (ulong i = 0; i < m; ++i)
            {
                for (ulong j = 0; j < n; ++j)
                {
                    A[i, j] = Convert.ToDouble(Console.ReadLine());
                }
            }

            // Поиск элементов под главной диагональю
            double[] b = new double[m * n / 2];
            ulong k = 0;
            for (ulong i = 0; i < m; ++i)
            {
                for (ulong j = 0; i > j ; ++j)
                {
                    b[k] = A[i, j];
                    ++k;
                }
            }

            foreach (double e in b) { Console.WriteLine(e); }

            // Поиск 3 наименьших элементов
            double min1 = double.MaxValue;
            double min2 = double.MaxValue;
            double min3 = double.MaxValue;

            foreach (double e in b)
            {
                if (e < min1) {
                    min3 = min2;
                    min2 = min1;
                    min1 = e;
                }
                else if (e < min2 && e > min1) {
                    min3 = min2;
                    min2 = e;
                }
                else if (e < min3 && e > min2) {
                    min3 = e;
                }
            }

            Console.WriteLine($"{min1} {min2} {min3}");
        }
        static void _5()
        {
            ulong n = Convert.ToUInt64(Console.ReadLine());
            long[,] A = new long[n, n];

            // Инициализация матрицы А
            for (ulong i = 0; i < n; ++i)
            {
                for (ulong j = 0; j < n; ++j)
                {
                    A[i, j] = Convert.ToInt64(Console.ReadLine());
                }
            }

            ulong center_x = n >> 1;  // n / 2
            ulong center_y = center_x;
            //dirj[dir]
            //dir = (dir + 1) % 4

        }
        static void _6()
        {

        }

        //static void _7()
        //{ }
        //static void _8()
        //{ }
        
        static void Main(string[] args)
        {
            //_1();
            //_2();
            //_3();
            //_4();
        }
    }
}
