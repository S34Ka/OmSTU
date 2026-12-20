using System;

class Program
{
    static void Main()
    {
        double a = 1.0;
        double b = 2.0;
        int[] parts = { 50, 100, 200, 400 };

        double exact = Exact(b) - Exact(a);

        Console.WriteLine("Задание 3. Вариант 8");
        Console.WriteLine("Интеграл от x^2 * ln(x) dx на интервале [1; 2]");
        Console.WriteLine($"Точное значение: {exact:F8}");
        Console.WriteLine();

        Console.WriteLine("   N прямоугольники   трапеции     погр. пр.     погр. тр.");
        Console.WriteLine(new string('-', 58));

        for (int k = 0; k < parts.Length; ++k)
        {
            int n = parts[k];
            double rect = Rectangle(a, b, n);
            double trap = Trapezoid(a, b, n);
            double errRect = Math.Abs(exact - rect);
            double errTrap = Math.Abs(exact - trap);

            string line = $"{n,4} {rect,13:F8} {trap,11:F8} {errRect,13:F8} {errTrap,13:F8}";
            Console.WriteLine(line);
        }

        double fineRect = Rectangle(a, b, 100);
        double fineTrap = Trapezoid(a, b, 100);
        double relRect = Math.Abs(exact - fineRect) / exact * 100.0;
        double relTrap = Math.Abs(exact - fineTrap) / exact * 100.0;

        Console.WriteLine();
        Console.WriteLine($"N = 100: метод прямоугольников I = {fineRect:F8}");
        Console.WriteLine($"N = 100: метод трапеций       I = {fineTrap:F8}");
        Console.WriteLine($"Относительная погрешность прямоугольников: {relRect:F4} %");
        Console.WriteLine($"Относительная погрешность трапеций:        {relTrap:F4} %");
    }

    static double F(double x)
    {
        return x * x * Math.Log(x);
    }

    static double Rectangle(double a, double b, int n)
    {
        double h = (b - a) / n;
        double sum = 0.0;

        for (int i = 0; i < n; ++i)
        {
            double x = a + (i + 0.5) * h;
            sum += F(x);
        }

        return sum * h;
    }

    static double Trapezoid(double a, double b, int n)
    {
        double h = (b - a) / n;
        double sum = (F(a) + F(b)) / 2.0;

        for (int i = 1; i < n; ++i)
        {
            sum += F(a + i * h);
        }

        return sum * h;
    }

    static double Exact(double x)
    {
        return x * x * x / 3.0 * Math.Log(x) - x * x * x / 9.0;
    }
}
