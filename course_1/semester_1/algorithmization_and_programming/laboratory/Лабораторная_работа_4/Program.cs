using System;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1(long[] numbers)
        {
            long sum = 0;
            ulong count = 0;
            foreach (long number in numbers)
            {
                long digitSum = 0;
                long temp = Math.Abs(number);
                while (temp > 0)
                {
                    digitSum += temp % 10;
                    temp /= 10;
                }

                bool isPrime = digitSum >= 2;
                for (long d = 2; d * d <= digitSum; ++d)
                {
                    if (digitSum % d == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }

                if (isPrime) { sum += number; }

                if (number > 0)
                {
                    temp = number;
                    while (temp > 0)
                    {
                        if (temp % 10 == 2)
                        {
                            ++count;
                            break;
                        }

                        temp /= 10;
                    }
                }
            }

            Console.WriteLine($"а) Сумма чисел с простой суммой цифр: {sum}");
            Console.WriteLine($"б) Количество положительных чисел с цифрой 2: {count}");
        }

        static void _2(ulong n)
        {
            ulong source = n;
            ulong product = 1;
            while (n > 0)
            {
                product *= n % 10;
                n /= 10;
            }

            Console.WriteLine($"Произведение цифр числа {source}: {product}");
        }

        static void _3(long[] numbers)
        {
            long best = long.MinValue;
            long position = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                long number = numbers[i];
                
                if (number < 0)
                {
                    long temp = -number;
                    long oddDigits = 0;

                    while (temp > 0)
                    {
                        if ((temp % 10) % 2 != 0) { ++oddDigits; }
                        temp /= 10;
                    }

                    if ((oddDigits % 2 == 0) && (number > best))
                    {
                        best = number;
                        position = i + 1;
                    }
                }
            }

            if (position > 0)
                Console.WriteLine($"Порядковый номер: {position}, величина: {best}");
            else
                Console.WriteLine("Подходящих отрицательных чисел нет");
        }

        static void _4(double[] numbers)
        {
            int countNumbers = numbers.Length;
            long count = 0;

            for (int i = 1; i < countNumbers - 1; ++i)
            {
                if (numbers[i] > numbers[i - 1] && numbers[i] > numbers[i + 1]) { ++count; }
            }

            Console.WriteLine($"Чисел, которые больше своих соседей: {count}");
        }

        static void _5(ulong n)
        {
            long source = n;
            long count = 0;
            long sum = 0;

            while (n > 0)
            {
                sum += n % 10;
                ++count;
                n /= 10;
            }

            Console.WriteLine($"Количество цифр числа {source}: {count}");
            Console.WriteLine($"Сумма цифр числа {source}: {sum}");
        }

        static void _6(double x)
        {
            double eps = 0.00001;
            double y = 1;
            long n = 1;
            double term = x / n;
            while (Math.Abs(term) > eps)
            {
                y += term;
                ++n;
                term = term * x / n;
            }

            Console.WriteLine($"y = {y}");
            Console.WriteLine($"EXP(x) = {Math.Exp(x)}");
            Console.WriteLine($"Разница: {Math.Abs(y - Math.Exp(x))}");
        }

        static void _7(double x)
        {
            double eps = 0.00001;
            double y = 0;
            double term = x;
            long n = 1;

            while (Math.Abs(term) > eps)
            {
                y += term;
                term = -term * x * x / ((n + 1) * (n + 2));
                n += 2;
            }

            Console.WriteLine($"y = {y}");
        }

        static void _8(double x)
        {
            double eps = 0.0001;
            double y = 0;
            double term = 1;
            long n = 0;

            while (Math.Abs(term) > eps)
            {
                y += term;
                term = -term * x * x / ((n + 1) * (n + 2));
                n += 2;
            }

            Console.WriteLine($"y = {y}");
            Console.WriteLine($"cos(x) = {Math.Cos(x)}");
            Console.WriteLine($"Разница: {Math.Abs(y - Math.Cos(x))}");
        }

        static void _9(long[] numbers)
        {
        long best = long.MinValue;
        long position = 0;

        for (int i = 0; i < numbers.Length; ++i)
        {
            long number = numbers[i];
            
            if (number > 0) continue;
            if (number <= best) continue;

            best = number;
            position = i + 1;
        }

        if (position > 0)
            Console.WriteLine($"Порядковый номер наибольшего отрицательного числа: {position}, величина: {best}");
        else
            Console.WriteLine("Отрицательных чисел нет");
        }

        static void _10(long[] numbers)
        {
            long changes = 0;
            for (int i = 0; i < numbers.Length - 1; ++i)
            {
                long curr = numbers[i];
                long next = numbers[i + 1];
                
                if (curr * next < 0)
                {
                    ++changes;
                }
            }

            Console.WriteLine($"Количество смен знака: {changes}");
        }

        static void _11()
        {
            long a = 1;
            long b = 1;
            long sum = 0;

            while (a <= 1000)
            {
                sum += a;
                long next = a + b;
                a = b;
                b = next;
            }

            Console.WriteLine($"Сумма чисел Фибоначчи, не превосходящих 1000: {sum}");
        }

        static void _12(ulong n)
        {
            ulong source = n;
            ulong reversed = 0;

            while (n > 0)
            {
                reversed = reversed * 10 + n % 10;
                n /= 10;
            }

            if (reversed == source)
            {
                Console.WriteLine($"Число {source} является палиндромом");
            }
            else
            {
                Console.WriteLine($"Число {source} не является палиндромом");
            }
        }

        static void Main(string[] args)
        {
            //
        }
    }
}
