using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1(double price)
        {
            for (byte i = 1; i < 11; ++i)
            {
                long price_to_n_kg = (long) price * i;
                Console.WriteLine($"Цена за {i} килогамм: {price_to_n_kg}");
            }
        }

        static void _2(long a, long b)
        {
            double avg = (a + b) * 0.5;
            Console.WriteLine($"Среднее арифметическое всех чисел от a до b: {avg}");
        }

        static void _3(double[] prices) {
            double acc = 0;

            foreach (double price in prices) { acc += price; }

            double avg = acc / prices.Length;
            Console.WriteLine($"Средняя цена товаров: {avg}");
        }

        static void _4()
        {
            ushort cnt_amebs = 1;
            for (byte i = 3; i < 25; i+=3) {
                cnt_amebs <<= 1;
                Console.WriteLine($"Количество клеток через {i} час: {cnt_amebs}");
            }
        }

        static void _5()
        {
            double ro_day = 10;
            double ro_from_7_day = ro_day;
            for (byte i = 2; i < 11; ++i)
            {
                ro_day *= 1.1;

                if (i <= 7) { ro_from_7_day += ro_day; }

                Console.WriteLine($"Пробег лыжника за {i} день: {ro_day}");
            }

            Console.WriteLine($"Пробег лыжника за первые 7 дней: {ro_from_7_day}");
        }

        static void _6(long[] range)
        {
            long sum = 0;
            long cnt_positive = 0;
            foreach (long element in range)
            {
                sum += element;

                if (element > 0) { ++cnt_positive; }
            }

            Console.WriteLine($"Сумма всех чисел: {sum}");
            Console.WriteLine($"Количество положительных чисел: {cnt_positive}");

        }

        static void _7()
        {
            double x = 1;

            for (byte i = 2; i < 11; ++i) { x += 1.0 / i; }

            Console.WriteLine($"x = {x}");
        }

        static void _8()
        {
            ulong z = 2;

            for (byte i = 4; i < 21; i+=2) { z *= i; }

            Console.WriteLine($"z = {z}");
        }

        static void _9()
        {
            long x = Convert.ToInt64(Console.ReadLine());
            double y = -x;

            for (byte i = 2; i < 10; ++i) { y += Math.Pow(-1, i) * Math.Pow(i, 2) * x; }

            Console.WriteLine($"y = {y}");
        }

        static void _10()
        {
            double x = Convert.ToDouble(Console.ReadLine());
            double y = x;

            for (byte i = 3; i < 18; i+=2) { y += x / i; }

            Console.WriteLine($"y = {y}");
        }

        static void _11()
        {
            ulong n = Convert.ToUInt64(Console.ReadLine());
            ulong y = 1;

            for (ulong i = 2; i <= n; ++i) { y *= i; }

            Console.WriteLine($"y = n! = {y}");
        }

        static void _12()
        {
            double y = 1;

            for (byte i = 1; i < 11; ++i) { y += Math.Pow(-1, i) * Math.Pow(3, i); }

            Console.WriteLine($"y = {y}");
        }

        static void _13(double[] arr)
        {
            cnt_bigger_then_heighberg = 0;
            for (int i = 1; i < arr.Length; ++i) {
                if (arr[i-1] < arr[i] && arr[i + 1] < arr[i])
                {

                }
            }
        }

        static void Main(string[] args)
        {
            //_1(67);
            //_2(1, 2);

            //double[] prices = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            //_3(prices);

            //_4();
            //_5();

            //long[] nums = { 1, -2, -3, 4, -5, 6, -7, 8, 9, 10, -11, 12, -13, 14, 15, 16, -17, 18, -19, 20 };
            //_6(nums);

            //_7();
            //_8();
            //_9();
            //_10();
            //_11();
            //_12();
            _13();
        }
    }
}
