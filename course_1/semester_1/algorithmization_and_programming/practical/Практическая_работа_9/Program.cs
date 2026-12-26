using System;

class Program
{
    static void Main() {
        //
    }

    static string _9(long[] sourceRatios, long[] sourceUnlucky, long[] sourceNominal, long[] targetRatios, long[] targetUnlucky)
    {
        int sourceCount = sourceNominal.Length;
        long[] sortedSourceUnlucky = (long[])sourceUnlucky.Clone();
        Array.Sort(sortedSourceUnlucky);
        long[] sortedTargetUnlucky = (long[])targetUnlucky.Clone();
        Array.Sort(sortedTargetUnlucky);
        long[] sourceDigits = new long[sourceCount];

        for (int i = 0; i < sourceCount; ++i)
        {
            long nominal = sourceNominal[i];
            long skipped = 0;

            for (int j = 0; j < sortedSourceUnlucky.Length && sortedSourceUnlucky[j] <= nominal; ++j)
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

        int targetCount = targetRatios.Length + 1;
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
                long high = real + sortedTargetUnlucky.Length + 1;

                while (low < high)
                {
                    long middle = low + (high - low) / 2;
                    long skipped = 0;

                    for (int j = 0; j < sortedTargetUnlucky.Length && sortedTargetUnlucky[j] <= middle; ++j)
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
