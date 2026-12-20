using System;

class Program
{
    static void Main()
    {
        double a = 1.0;
        double b = 1.5;
        double eps = 0.001;

        Console.WriteLine("Задание 2. Вариант 8");
        Console.WriteLine("f(x) = x * e^x - 2 * x^2 - 1 = 0");
        Console.WriteLine($"Интервал [{a:F1}; {b:F1}], точность eps = {eps}");
        Console.WriteLine($"f({a:F1}) = {F(a):F6}, f({b:F1}) = {F(b):F6}");
        Console.WriteLine();

        if (F(a) * F(b) > 0.0)
        {
            Console.WriteLine("На концах интервала функция имеет одинаковые знаки, корня нет");
            return;
        }

        Console.WriteLine("  N          a          b          x        f(x)        b - a");
        Console.WriteLine("-----------------------------------------------------------------");

        int iter = 0;
        double left = a;
        double right = b;
        double mid = left;

        while (right - left > 2.0 * eps)
        {
            ++iter;
            mid = (left + right) / 2.0;
            double fm = F(mid);
            string row = $"{iter,3} {left,10:F6} {right,10:F6} {mid,10:F6} " +
                $"{fm,12:F6} {right - left,11:F6}";
            Console.WriteLine(row);
            if (F(left) * fm <= 0.0)
            {
                right = mid;
            }
            else
            {
                left = mid;
            }
        }

        mid = (left + right) / 2.0;
        double delta = (right - left) / 2.0;

        Console.WriteLine();
        Console.WriteLine($"Корень: x = {mid:F6}");
        Console.WriteLine($"f(x) = {F(mid):E4}");
        Console.WriteLine($"Достигнутая точность: {delta:F6} <= {eps}");
        Console.WriteLine($"Число итераций: {iter}");
    }

    static double F(double x)
    {
        return x * Math.Exp(x) - 2.0 * x * x - 1.0;
    }
}
