using System;

class Program
{
    static void Main() {
        //
    }

    static string _10(int[][] details, int[][] halves)
    {
        int n = details.Length;
        int halfCount = 2 * n;
        int[] detailByKey = new int[1048576];

        for (int i = 0; i < n; ++i)
        {
            int[] groups = new int[4];

            for (int j = 0; j < 4; ++j)
            {
                groups[j] = _10group(details[i], j * 5);
            }

            for (int shift = 0; shift < 4; ++shift)
            {
                int a = groups[shift];
                int b = groups[(shift + 1) % 4];
                int c = groups[(shift + 2) % 4];
                int d = groups[(shift + 3) % 4];

                detailByKey[_10pack(a, b, c, d)] = i + 1;
                detailByKey[_10pack(_10reverse(a), _10reverse(d), _10reverse(c), _10reverse(b))] = i + 1;
            }
        }

        int[][] front = new int[halfCount][];
        int[][] back = new int[halfCount][];

        for (int i = 0; i < halfCount; ++i)
        {
            int g0 = _10group(halves[i], 0);
            int g1 = _10group(halves[i], 5);
            int g2 = _10group(halves[i], 10);
            int r0 = _10reverse(g0);
            int r1 = _10reverse(g1);
            int r2 = _10reverse(g2);

            front[i] = new int[] { g0, g1, g2, r2, r1, r0 };
            back[i] = new int[] { r0, r1, r2, g2, g1, g0 };
        }

        int[][] candidates = new int[n][];
        int[] candidateCounts = new int[n];

        for (int i = 0; i < n; ++i)
        {
            candidates[i] = new int[16];
        }

        for (int i = 0; i < halfCount; ++i)
        {
            for (int j = i + 1; j < halfCount; ++j)
            {
                int code = i * halfCount + j;

                for (int fi = 0; fi < 2; ++fi)
                {
                    int f = fi * 3;
                    int top = front[i][f];
                    int middle = front[i][f + 1];
                    int bottom = front[i][f + 2];

                    for (int bj = 0; bj < 2; ++bj)
                    {
                        int b = bj * 3;

                        if (top != back[j][b] || bottom != back[j][b + 2])
                        {
                            continue;
                        }

                        int detail = detailByKey[_10pack(top, back[j][b + 1], bottom, middle)] - 1;

                        if (detail >= 0)
                        {
                            candidates[detail][candidateCounts[detail]] = code;
                            ++candidateCounts[detail];
                        }
                    }
                }

                for (int fj = 0; fj < 2; ++fj)
                {
                    int f = fj * 3;
                    int top = front[j][f];
                    int middle = front[j][f + 1];
                    int bottom = front[j][f + 2];

                    for (int bi = 0; bi < 2; ++bi)
                    {
                        int b = bi * 3;

                        if (top != back[i][b] || bottom != back[i][b + 2])
                        {
                            continue;
                        }

                        int detail = detailByKey[_10pack(top, back[i][b + 1], bottom, middle)] - 1;

                        if (detail >= 0)
                        {
                            candidates[detail][candidateCounts[detail]] = code;
                            ++candidateCounts[detail];
                        }
                    }
                }
            }
        }

        int[] chosen = new int[n];

        for (int i = 0; i < n; ++i)
        {
            chosen[i] = -1;
        }

        bool[] used = new bool[halfCount];
        _10search(candidates, candidateCounts, chosen, used);
        string result = "";

        for (int i = 0; i < n; ++i)
        {
            if (i > 0)
            {
                result += "\n";
            }

            int code = chosen[i];
            result += $"{code / halfCount + 1} {code % halfCount + 1}";
        }

        return result;
    }

    static int _10group(int[] row, int offset)
    {
        int value = 0;

        for (int i = 0; i < 5; ++i)
        {
            value = value * 2 + row[offset + i];
        }

        return value;
    }

    static int _10reverse(int value)
    {
        int result = 0;

        for (int i = 0; i < 5; ++i)
        {
            result = result * 2 + value % 2;
            value /= 2;
        }

        return result;
    }

    static int _10pack(int a, int b, int c, int d)
    {
        return ((a * 32 + b) * 32 + c) * 32 + d;
    }

    static bool _10search(int[][] candidates, int[] counts, int[] chosen, bool[] used)
    {
        int n = chosen.Length;
        int halfCount = used.Length;
        int pick = -1;
        int best = int.MaxValue;

        for (int detail = 0; detail < n; ++detail)
        {
            if (chosen[detail] != -1)
            {
                continue;
            }

            int available = 0;

            for (int i = 0; i < counts[detail]; ++i)
            {
                int code = candidates[detail][i];
                int a = code / halfCount;
                int b = code % halfCount;

                if (!used[a] && !used[b])
                {
                    ++available;
                }
            }

            if (available == 0)
            {
                return false;
            }

            if (available < best)
            {
                best = available;
                pick = detail;
            }
        }

        if (pick == -1)
        {
            return true;
        }

        for (int i = 0; i < counts[pick]; ++i)
        {
            int code = candidates[pick][i];
            int a = code / halfCount;
            int b = code % halfCount;

            if (used[a] || used[b])
            {
                continue;
            }

            used[a] = true;
            used[b] = true;
            chosen[pick] = code;

            if (_10search(candidates, counts, chosen, used))
            {
                return true;
            }

            used[a] = false;
            used[b] = false;
            chosen[pick] = -1;
        }

        return false;
    }
}
