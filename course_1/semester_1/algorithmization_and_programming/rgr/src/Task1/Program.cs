using System;

class Program
{
    static void Main()
    {
        double a = -4.0;
        double b = 4.0;
        int n = 12;
        int count = n + 1;
        double[] x = new double[count];
        double[] f1 = new double[count];
        double[] f2 = new double[count];

        double h = (b - a) / n;

        for (int i = 0; i < count; ++i)
        {
            x[i] = a + i * h;
            f1[i] = F1(x[i]);
            f2[i] = F2(x[i]);
        }

        Console.WriteLine("Задание 1. Вариант 8");
        Console.WriteLine($"F1(x) = x^3 * e^(2x),  F2(x) = x * ln^2(x)");
        Console.WriteLine($"Интервал [{a:F1}; {b:F1}], n = {n}, шаг h = {h:F6}");
        Console.WriteLine();

        PrintTable(x, f1, f2);
        PrintGraph("F1(x) = x^3 * e^(2x)", x, f1);
        PrintGraph("F2(x) = x * ln^2(x)", x, f2);
    }

    static double F1(double x)
    {
        return x * x * x * Math.Exp(2.0 * x);
    }

    static double F2(double x)
    {
        if (x <= 0.0)
        {
            return double.NaN;
        }
        double ln = Math.Log(x);
        return x * ln * ln;
    }

    static string Cell(double value)
    {
        if (double.IsNaN(value))
        {
            return "-";
        }
        return value.ToString("F6");
    }

    static void PrintTable(double[] x, double[] f1, double[] f2)
    {
        Console.WriteLine("     x            F1(x)            F2(x)");
        Console.WriteLine("------------------------------------------");

        for (int i = 0; i < x.Length; ++i)
        {
            Console.WriteLine($"{x[i],10:F4} {Cell(f1[i]),16} {Cell(f2[i]),16}");
        }

        Console.WriteLine();
    }

    static void PrintGraph(string title, double[] x, double[] y)
    {
        int rows = 18;
        int cols = 66;
        double xMin = double.MaxValue;
        double xMax = double.MinValue;
        double yMin = double.MaxValue;
        double yMax = double.MinValue;

        for (int i = 0; i < x.Length; ++i)
        {
            if (double.IsNaN(y[i]))
            {
                continue;
            }
            if (x[i] < xMin)
            {
                xMin = x[i];
            }
            if (x[i] > xMax)
            {
                xMax = x[i];
            }
            if (y[i] < yMin)
            {
                yMin = y[i];
            }
            if (y[i] > yMax)
            {
                yMax = y[i];
            }
        }

        if (yMax - yMin < 1e-9)
        {
            yMax = yMin + 1.0;
        }

        char[,] field = new char[rows, cols];

        for (int r = 0; r < rows; ++r)
        {
            for (int c = 0; c < cols; ++c)
            {
                field[r, c] = ' ';
            }
        }

        for (int i = 0; i < x.Length; ++i)
        {
            if (double.IsNaN(y[i]))
            {
                continue;
            }
            int c = (int)Math.Round((x[i] - xMin) / (xMax - xMin) * (cols - 1));
            int r = (int)Math.Round((yMax - y[i]) / (yMax - yMin) * (rows - 1));
            if (c >= 0 && c < cols && r >= 0 && r < rows)
            {
                field[r, c] = '*';
            }
        }

        int zeroRow = (int)Math.Round(yMax / (yMax - yMin) * (rows - 1));

        if (yMin <= 0.0 && yMax >= 0.0)
        {
            for (int c = 0; c < cols; ++c)
            {
                if (field[zeroRow, c] == ' ')
                {
                    field[zeroRow, c] = '-';
                }
            }
        }

        Console.WriteLine(title);
        Console.WriteLine();

        for (int r = 0; r < rows; ++r)
        {
            double value = yMax - (yMax - yMin) * r / (rows - 1);
            string label = value.ToString("F3");
            Console.Write($"{label,12} |");
            for (int c = 0; c < cols; ++c)
            {
                Console.Write(field[r, c]);
            }
            Console.WriteLine();
        }

        Console.WriteLine($"{new string(' ', 12)} +{new string('-', cols)}");
        Console.WriteLine($"{xMin,12:F3} {xMax,66:F3}");
        Console.WriteLine();
    }
}
