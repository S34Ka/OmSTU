using System;

class Program
{
    static void Main()
    {
        string[] tokens = Console.In.ReadToEnd().Split(new char[] { ' ', '\t', '\r', '\n', '\u00A0' }, StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length == 0)
        {
            return;
        }

        Console.WriteLine($"{_2(tokens)}");
    }

    static string _2(string[] tokens)
    {
        int n = int.Parse(tokens[0]);
        int p = 1;
        int bestIndex = 0;
        double bestPrice = double.MaxValue;

        for (int i = 1; i <= n; ++i)
        {
            double x1 = double.Parse(tokens[p], System.Globalization.CultureInfo.InvariantCulture);
            ++p;
            double y1 = double.Parse(tokens[p], System.Globalization.CultureInfo.InvariantCulture);
            ++p;
            double z1 = double.Parse(tokens[p], System.Globalization.CultureInfo.InvariantCulture);
            ++p;
            double x2 = double.Parse(tokens[p], System.Globalization.CultureInfo.InvariantCulture);
            ++p;
            double y2 = double.Parse(tokens[p], System.Globalization.CultureInfo.InvariantCulture);
            ++p;
            double z2 = double.Parse(tokens[p], System.Globalization.CultureInfo.InvariantCulture);
            ++p;
            double c1 = double.Parse(tokens[p], System.Globalization.CultureInfo.InvariantCulture);
            ++p;
            double c2 = double.Parse(tokens[p], System.Globalization.CultureInfo.InvariantCulture);
            ++p;

            double s1 = 2.0 * (x1 * y1 + x1 * z1 + y1 * z1);
            double v1 = x1 * y1 * z1;
            double s2 = 2.0 * (x2 * y2 + x2 * z2 + y2 * z2);
            double v2 = x2 * y2 * z2;

            double price = 1000.0 * (c1 * s2 - c2 * s1) / (v1 * s2 - v2 * s1);

            if (price < bestPrice - 1e-9)
            {
                bestPrice = price;
                bestIndex = i;
            }
        }

        return $"{bestIndex} {bestPrice.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}";
    }
}
