using System;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1(double price)
        {
            for (ulong weight = 1; weight <= 10; ++weight)
            {
                double price_per_kilogram = price * weight;
                Console.WriteLine($"{weight} кг конфет стоит {price_per_kilogram}");
            }
        }

        static void _2(ulong a, ulong b)
        {
            double arithmetic_mean = (a + b) * 0.5;
            Console.WriteLine($"{arithmetic_mean}");
        }

        static void _3(double[] prices)
        {
            double sum = 0;
            foreach(double price in prices) { sum += price; }

            double average_cost = sum / prices.Length;
            Console.WriteLine($"Средняя стоимость товара равна {average_cost}");
        }

        static void _4()
        {
            ulong cells = 1;

            for (ulong hour = 3; hour <= 24; hour += 3)
            {
                cells *= 2;
                Console.WriteLine($"Через {hour} ч количество клеток: {cells}");
            }
        }

        static void _5()
        {
            double distance = 10;
            double total = distance;

            for (ulong day = 2; day <= 10; ++day)
            {
                distance *= 1.1;
                Console.WriteLine($"За {day}-й день лыжник пробежал {distance:F2} км");

                if (day <= 7) { total += distance; }
            }

            Console.WriteLine($"Суммарный путь за первые 7 дней равен {total} км");
        }

        static void _6(long[] numbers)
        {
            long sum = 0;
            ulong positive = 0;

            foreach (long number in numbers)
            {
                sum += number;
                if (number > 0) { ++positive; }
            }

            Console.WriteLine($"Сумма всех чисел последовательности равна {sum}");
            Console.WriteLine($"Количество положительных чисел равно {positive}");
        }

        static void _7()
        {
            double x = 0;

            for (ulong i = 1; i <= 10; ++i)
            {
                x += 1.0 / i;
            }

            Console.WriteLine($"X = {x}");
        }

        static void _8()
        {
            ulong z = 1;

            for (ulong i = 2; i <= 20; i += 2)
            {
                z *= i;
            }

            Console.WriteLine($"Z = {z}");
        }

        static void _9()
        {
            double x = Convert.ToDouble(Console.ReadLine());
            double y = 0;
            long sign = -1;

            for (ulong k = 1; k <= 9; ++k)
            {
                y += sign * k * k * x;
                sign = -sign;
            }

            Console.WriteLine($"Y = {y}");
        }

        static void _10()
        {
            double x = Convert.ToDouble(Console.ReadLine());
            double y = 0;

            for (ulong i = 1; i <= 17; i += 2)
            {
                y += x / i;
            }

            Console.WriteLine($"Y = {y}");
        }

        static void _11()
        {
            ulong n = Convert.ToUInt64(Console.ReadLine());
            ulong y = 1;

            for (ulong i = 2; i <= n; ++i)
            {
                y *= i;
            }

            Console.WriteLine($"Y = {y}");
        }

        static void _12()
        {
            long y = 1;
            ulong term = 1;

            for (ulong i = 1; i <= 10; ++i)
            {
                term *= 3;

                if (i % 2 == 1)
                {
                    y -= term;
                }
                else
                {
                    y += term;
                }
            }

            Console.WriteLine($"Y = {y}");
        }

        static void _13(double[] numbers)
        {
            ulong count = 0;
            for (int i = 1; i < numbers.Length - 1; ++i)
            {
                if (numbers[i] > numbers[i - 1] && numbers[i] > numbers[i + 1])
                {
                    ++count;
                }
            }

            Console.WriteLine($"Чисел, которые больше своих соседей: {count}");
        }

        static void _14(long[] numbers)
        {
            ulong changes = 0;

            for (int i = 1; i < numbers.Length; ++i)
            {
                if (numbers[i] * numbers[i - 1] < 0)
                {
                    ++changes;
                }
            }

            Console.WriteLine($"Знак меняется {changes} раз");
        }

        static void _15(ulong n)
        {
            ulong sum = 1;
            ulong limit = (ulong)Math.Sqrt(n);

            for (ulong i = 2; i <= limit; ++i)
            {
                if (n % i == 0)
                {
                    sum += i;
                    ulong paired = n / i;
                    if (paired != i) {sum += paired;}
                }
            }

            if (sum == n)
            {
                Console.WriteLine($"Число {n} является совершенным");
            }
            else
            {
                Console.WriteLine($"Число {n} не является совершенным");
            }
        }

        static void Main(string[] args)
        {
            // 
        }
    }
}
