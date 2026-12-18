using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1(int a, int b, int c)
        {
            if (a == 1 || a == 2 || a == 3) {
                Console.WriteLine($"{a} это 1, 2 или 3");
            }

            if (b == 1 || b == 2 || b == 3)
            {
                Console.WriteLine($"{b} это 1, 2 или 3");
            }

            if (c == 1 || c == 2 || c == 3)
            {
                Console.WriteLine($"{c} это 1, 2 или 3");
            }
        }

        static void _2(int a, int b, int c)
        {
            if (a < b)
            {
                if (a < c)
                {
                    Console.WriteLine(a);
                }
                else
                {
                    Console.WriteLine(c);
                }
            }
            else if (a < c)
            {
                if (a < b)
                {
                    Console.WriteLine(a);
                }
                else
                {
                    Console.WriteLine(b);
                }
            }
            else if (b < c)
            {
                if (b < a)
                {
                    Console.WriteLine(b);
                }
                else
                {
                    Console.WriteLine(a);
                }
            }
        }

        static void _3(int year)
        {
            if (year % 4 != 0) {
                Console.WriteLine("НЕ високосный");
            }
            else
            {
                if ((year % 100) != 0)
                {
                    Console.WriteLine("Високосный");
                }
                else
                {
                    if (year % 400 == 0)
                    {
                        Console.WriteLine("Високосный");
                    }
                    else
                    {
                        Console.WriteLine("НЕ високосный");
                    }
                }
            }
        }

        static void _4(int price)
        {
            if (price > 1000)
            {
                Console.WriteLine($"{price * 0.95} цена со скидкой");
            }
            else if (price > 500)
            {
                Console.WriteLine($"{price * 0.97} цена со скидкой");
            }
        }

        static void _5(int number)
        {
            switch (number)
            {
                case 1:
                    Console.WriteLine("Январь");
                    break;
                case 2:
                    Console.WriteLine("Февраль");
                    break;
                case 3:
                    Console.WriteLine("Март");
                    break;
                case 4:
                    Console.WriteLine("Апрель");
                    break;
                case 5:
                    Console.WriteLine("Май");
                    break;
                case 6:
                    Console.WriteLine("Июнь");
                    break;
                case 7:
                    Console.WriteLine("Июль");
                    break;
                case 8:
                    Console.WriteLine("Август");
                    break;
                case 9:
                    Console.WriteLine("Сентябрь");
                    break;
                case 10:
                    Console.WriteLine("Октябрь");
                    break;
                case 11:
                    Console.WriteLine("Ноябрь");
                    break;
                case 12:
                    Console.WriteLine("Декабрь");
                    break;
            }
        }

        static void _6(int a, int b, int c)
        {
            int cnt = 0;
            if (a > 0)
            {
                ++cnt;
            }

            if (b > 0)
            {
                ++cnt;
            }

            if (c > 0)
            {
                ++cnt;
            }

            Console.WriteLine($"количество положительных чисел: {cnt}");
        }

        static void _7(int x, int y)
        {
            if (x > 0) {
                if (y > 0) {
                    Console.WriteLine("1 Четверть");
                }
                else
                {
                    Console.WriteLine("4 Четверть");
                }
            }
            else
            {
                if (y > 0)
                {
                    Console.WriteLine("2 Четверть");
                }
                else
                {
                    Console.WriteLine("3 Четверть");
                }
            }
        }

        static void _8(int number)
        {
            switch (number)
            {
                case 0:
                    Console.WriteLine("Ноль");
                    break;
                case 1:
                    Console.WriteLine("Один");
                    break;
                case 2:
                    Console.WriteLine("Два");
                    break;
                case 3:
                    Console.WriteLine("Три");
                    break;
                case 4:
                    Console.WriteLine("Четыре");
                    break;
                case 5:
                    Console.WriteLine("Пять");
                    break;
                case 6:
                    Console.WriteLine("Шесть");
                    break;
                case 7:
                    Console.WriteLine("Семь");
                    break;
                case 8:
                    Console.WriteLine("Восемь");
                    break;
                case 9:
                    Console.WriteLine("Девять");
                    break;
            }
        }

        static void _9(int k)
        {
            switch (k % 7)
            {
                case 0:
                    Console.WriteLine("Воскресенье");
                    break;
                case 1:
                    Console.WriteLine("Понедельник");
                    break;
                case 2:
                    Console.WriteLine("Вторник");
                    break;
                case 3:
                    Console.WriteLine("Среда");
                    break;
                case 4:
                    Console.WriteLine("Четверг");
                    break;
                case 5:
                    Console.WriteLine("Пятница");
                    break;
                case 6:
                    Console.WriteLine("Суббота");
                    break;
            }
        }

        static void _10(int n)
        {
            switch (n)
            {
                case 1:
                    int r = Convert.ToInt32(Console.ReadLine());
                    double s = 2.0 * Math.PI * r;
                    Console.WriteLine($"{s} площадь круга");
                    break;
                case 2:
                    int r = Convert.ToInt32(Console.ReadLine());
                    double v = 4.0 / 3.0 * Math.PI * Math.Pow(r, 3);
                    Console.WriteLine($"{v} объём шара");
                    break;
                case 3:
                    int r = Convert.ToInt32(Console.ReadLine());
                    int h = Convert.ToInt32(Console.ReadLine());
                    double v = Math.PI * r * r * h;
                    Console.WriteLine($"{v} объём цилиндра");
                    break;
                case 4:
                    double s = 4.0 * Math.PI * r * r;
                    Console.WriteLine($"{v} площадь сферы");
                    break;
            }
        }

        static void _11(int n)
        {
            switch (n)
            {
                case 1:
                    int a = Convert.ToInt32(Console.ReadLine());
                    int b = Convert.ToInt32(Console.ReadLine());
                    double s = a * b;
                    Console.WriteLine($"{s} площадь прямоугольника");
                    break;
                case 2:
                    a = Convert.ToInt32(Console.ReadLine());
                    int h = Convert.ToInt32(Console.ReadLine());
                    s = a * h;
                    Console.WriteLine($"{s} площадь параллелограмма");
                    break;
                case 3:
                    a = Convert.ToInt32(Console.ReadLine());
                    b = Convert.ToInt32(Console.ReadLine());
                    h = Convert.ToInt32(Console.ReadLine());
                    s = 0.5 * (a + b) * h;
                    Console.WriteLine($"{s} площадь трапеции");
                    break;
            }
        }

        static void _11(int n)
        {

        }

        static void Main(string[] args)
        {
            _1(1, 9, 3);
            //_2(1, 2, 3);
            _3(300);
            _4(997);
            _5(2);
            _6(9, -9, 0);
            _7(1, 2);
            _8(9);
            _9(13);
            _10(1);
            _11(2);
        }
    }
}
