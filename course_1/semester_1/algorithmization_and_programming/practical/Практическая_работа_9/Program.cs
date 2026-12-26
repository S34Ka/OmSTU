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

        Console.WriteLine($"{_9(tokens)}");
    }

    static string _9(string[] tokens)
    {
        int p = 0;
        int sourceCount = int.Parse(tokens[p]);
        ++p;
        long[] sourceRatios = new long[sourceCount - 1];

        for (int i = 0; i < sourceCount - 1; ++i)
        {
            sourceRatios[i] = long.Parse(tokens[p]);
            ++p;
        }

        int sourceUnluckyCount = int.Parse(tokens[p]);
        ++p;
        long[] sourceUnlucky = new long[sourceUnluckyCount];

        for (int i = 0; i < sourceUnluckyCount; ++i)
        {
            sourceUnlucky[i] = long.Parse(tokens[p]);
            ++p;
        }

        Array.Sort(sourceUnlucky);

        int targetCount = int.Parse(tokens[p]);
        ++p;
        long[] targetRatios = new long[targetCount - 1];

        for (int i = 0; i < targetCount - 1; ++i)
        {
            targetRatios[i] = long.Parse(tokens[p]);
            ++p;
        }

        int targetUnluckyCount = int.Parse(tokens[p]);
        ++p;
        long[] targetUnlucky = new long[targetUnluckyCount];

        for (int i = 0; i < targetUnluckyCount; ++i)
        {
            targetUnlucky[i] = long.Parse(tokens[p]);
            ++p;
        }

        Array.Sort(targetUnlucky);

        long[] sourceDigits = new long[sourceCount];

        for (int i = 0; i < sourceCount; ++i)
        {
            long nominal = long.Parse(tokens[p]);
            ++p;
            long skipped = 0;

            for (int j = 0; j < sourceUnlucky.Length && sourceUnlucky[j] <= nominal; ++j)
            {
                ++skipped;
            }

            sourceDigits[i] = nominal - skipped;
        }

        long total = sourceDigits[0];

        for (int i = 0; i < sourceCount - 1; ++i)
        {
            total = total * sourceRatios[i] + sourceDigits[i + 1];
        }

        long[] targetReal = new long[targetCount];
        long remainder = total;

        for (int i = targetCount - 2; i >= 0; --i)
        {
            targetReal[i + 1] = remainder % targetRatios[i];
            remainder /= targetRatios[i];
        }

        targetReal[0] = remainder;

        string result = "";

        for (int i = 0; i < targetCount; ++i)
        {
            long real = targetReal[i];
            long nominal;

            if (real == 0)
            {
                nominal = 0;
            }
            else
            {
                long low = real;
                long high = real + targetUnlucky.Length + 1;

                while (low < high)
                {
                    long middle = low + (high - low) / 2;
                    long skipped = 0;

                    for (int j = 0; j < targetUnlucky.Length && targetUnlucky[j] <= middle; ++j)
                    {
                        ++skipped;
                    }

                    if (middle - skipped >= real)
                    {
                        high = middle;
                    }
                    else
                    {
                        low = middle + 1;
                    }
                }

                nominal = low;
            }

            if (i > 0)
            {
                result += " ";
            }

            result += $"{nominal}";
        }

        return result;
    }
}
