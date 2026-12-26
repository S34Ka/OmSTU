using System;

class Program
{
    static void Main() {
        //
    }

    static string _2(double[][] firms)
    {
        int bestIndex = 0;
        double bestPrice = double.MaxValue;

        for (int i = 0; i < firms.Length; ++i)
        {
            double x1 = firms[i][0];
            double y1 = firms[i][1];
            double z1 = firms[i][2];
            double x2 = firms[i][3];
            double y2 = firms[i][4];
            double z2 = firms[i][5];
            double c1 = firms[i][6];
            double c2 = firms[i][7];

            double s1 = 2.0 * (x1 * y1 + x1 * z1 + y1 * z1);
            double v1 = x1 * y1 * z1;
            double s2 = 2.0 * (x2 * y2 + x2 * z2 + y2 * z2);
            double v2 = x2 * y2 * z2;

            double price = 1000.0 * (c1 * s2 - c2 * s1) / (v1 * s2 - v2 * s1);

            if (price < bestPrice - 1e-9)
            {
                bestPrice = price;
                bestIndex = i + 1;
            }
        }

        return $"{bestIndex} {bestPrice.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}";
    }
}
