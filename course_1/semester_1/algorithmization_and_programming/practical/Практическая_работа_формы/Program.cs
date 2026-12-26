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

        Console.WriteLine($"{_10(tokens)}");
    }

    static string _10(string[] tokens)
    {
        int n = int.Parse(tokens[0]);
        int p = 1;
        int halfCount = 2 * n;
        int[] rev5 = new int[32];

        for (int x = 0; x < 32; ++x)
        {
            int value = x;
            int reversed = 0;

            for (int k = 0; k < 5; ++k)
            {
                reversed = (reversed << 1) | (value & 1);
                value >>= 1;
            }

            rev5[x] = reversed;
        }

        int _10pack(int a, int b, int c, int d)
        {
            return ((a * 32 + b) * 32 + c) * 32 + d;
        }

        System.Collections.Generic.Dictionary<int, int> detailByKey = new System.Collections.Generic.Dictionary<int, int>();

        for (int i = 0; i < n; ++i)
        {
            int[] groups = new int[4];

            for (int j = 0; j < 4; ++j)
            {
                int bits = 0;

                for (int k = 0; k < 5; ++k)
                {
                    bits = (bits << 1) | (tokens[p][0] - '0');
                    ++p;
                }

                groups[j] = bits;
            }

            for (int shift = 0; shift < 4; ++shift)
            {
                int keyOne = _10pack(groups[shift], groups[(shift + 1) & 3], groups[(shift + 2) & 3], groups[(shift + 3) & 3]);
                detailByKey[keyOne] = i;
                int keyTwo = _10pack(rev5[groups[shift]], rev5[groups[(shift + 3) & 3]], rev5[groups[(shift + 2) & 3]], rev5[groups[(shift + 1) & 3]]);
                detailByKey[keyTwo] = i;
            }
        }

        int[][] front = new int[halfCount][];
        int[][] back = new int[halfCount][];

        for (int i = 0; i < halfCount; ++i)
        {
            int[] groups = new int[3];

            for (int j = 0; j < 3; ++j)
            {
                int bits = 0;

                for (int k = 0; k < 5; ++k)
                {
                    bits = (bits << 1) | (tokens[p][0] - '0');
                    ++p;
                }

                groups[j] = bits;
            }

            int r0 = rev5[groups[0]];
            int r1 = rev5[groups[1]];
            int r2 = rev5[groups[2]];
            front[i] = new int[] { groups[0], groups[1], groups[2], r2, r1, r0 };
            back[i] = new int[] { r0, r1, r2, groups[2], groups[1], groups[0] };
        }

        System.Collections.Generic.HashSet<int>[] candidateCodes = new System.Collections.Generic.HashSet<int>[n];

        for (int i = 0; i < n; ++i)
        {
            candidateCodes[i] = new System.Collections.Generic.HashSet<int>();
        }

        for (int i = 0; i < halfCount; ++i)
        {
            for (int j = i + 1; j < halfCount; ++j)
            {
                int code = i * halfCount + j;

                for (int fi = 0; fi < 2; ++fi)
                {
                    int ia = fi * 3;
                    int top = front[i][ia];
                    int middle = front[i][ia + 1];
                    int bottom = front[i][ia + 2];

                    for (int bj = 0; bj < 2; ++bj)
                    {
                        int ib = bj * 3;

                        if (top != back[j][ib] || bottom != back[j][ib + 2])
                        {
                            continue;
                        }

                        int detail;

                        if (detailByKey.TryGetValue(_10pack(top, back[j][ib + 1], bottom, middle), out detail))
                        {
                            candidateCodes[detail].Add(code);
                        }
                    }
                }

                for (int fj = 0; fj < 2; ++fj)
                {
                    int ja = fj * 3;
                    int top = front[j][ja];
                    int middle = front[j][ja + 1];
                    int bottom = front[j][ja + 2];

                    for (int bi = 0; bi < 2; ++bi)
                    {
                        int ib = bi * 3;

                        if (top != back[i][ib] || bottom != back[i][ib + 2])
                        {
                            continue;
                        }

                        int detail;

                        if (detailByKey.TryGetValue(_10pack(top, back[i][ib + 1], bottom, middle), out detail))
                        {
                            candidateCodes[detail].Add(code);
                        }
                    }
                }
            }
        }

        System.Collections.Generic.List<int> edgeCodes = new System.Collections.Generic.List<int>();
        System.Collections.Generic.List<int> edgeDetails = new System.Collections.Generic.List<int>();
        System.Collections.Generic.List<int>[] detailEdges = new System.Collections.Generic.List<int>[n];
        System.Collections.Generic.List<int>[] halfEdges = new System.Collections.Generic.List<int>[halfCount];

        for (int i = 0; i < n; ++i)
        {
            detailEdges[i] = new System.Collections.Generic.List<int>();
        }

        for (int i = 0; i < halfCount; ++i)
        {
            halfEdges[i] = new System.Collections.Generic.List<int>();
        }

        for (int d = 0; d < n; ++d)
        {
            foreach (int code in candidateCodes[d])
            {
                int u = code / halfCount;
                int v = code % halfCount;
                int e = edgeCodes.Count;
                edgeCodes.Add(code);
                edgeDetails.Add(d);
                detailEdges[d].Add(e);
                halfEdges[u].Add(e);
                halfEdges[v].Add(e);
            }
        }

        int edgeCount = edgeCodes.Count;
        int[] edgeU = new int[edgeCount];
        int[] edgeV = new int[edgeCount];
        int[] edgeDetail = new int[edgeCount];

        for (int e = 0; e < edgeCount; ++e)
        {
            int code = edgeCodes[e];
            edgeU[e] = code / halfCount;
            edgeV[e] = code % halfCount;
            edgeDetail[e] = edgeDetails[e];
        }

        bool _10propagate(int[] chosen, bool[] removed, bool[] halfUsed)
        {
            bool changed = true;

            while (changed)
            {
                changed = false;

                for (int d = 0; d < n; ++d)
                {
                    if (chosen[d] != -1)
                    {
                        continue;
                    }

                    int alive = -1;
                    int count = 0;

                    foreach (int e in detailEdges[d])
                    {
                        if (!removed[e])
                        {
                            alive = e;
                            ++count;
                        }
                    }

                    if (count == 0)
                    {
                        return false;
                    }

                    if (count == 1)
                    {
                        int u = edgeU[alive];
                        int v = edgeV[alive];

                        if (halfUsed[u] || halfUsed[v])
                        {
                            return false;
                        }

                        chosen[d] = alive;
                        halfUsed[u] = true;
                        halfUsed[v] = true;

                        foreach (int x in detailEdges[d])
                        {
                            removed[x] = true;
                        }

                        foreach (int x in halfEdges[u])
                        {
                            removed[x] = true;
                        }

                        foreach (int x in halfEdges[v])
                        {
                            removed[x] = true;
                        }

                        changed = true;
                    }
                }

                if (changed)
                {
                    continue;
                }

                for (int h = 0; h < halfCount; ++h)
                {
                    if (halfUsed[h])
                    {
                        continue;
                    }

                    int alive = -1;
                    int count = 0;

                    foreach (int e in halfEdges[h])
                    {
                        if (!removed[e])
                        {
                            alive = e;
                            ++count;
                        }
                    }

                    if (count == 0)
                    {
                        return false;
                    }

                    if (count == 1)
                    {
                        int d = edgeDetail[alive];
                        int u = edgeU[alive];
                        int v = edgeV[alive];

                        if (chosen[d] != -1 || halfUsed[u] || halfUsed[v])
                        {
                            return false;
                        }

                        chosen[d] = alive;
                        halfUsed[u] = true;
                        halfUsed[v] = true;

                        foreach (int x in detailEdges[d])
                        {
                            removed[x] = true;
                        }

                        foreach (int x in halfEdges[u])
                        {
                            removed[x] = true;
                        }

                        foreach (int x in halfEdges[v])
                        {
                            removed[x] = true;
                        }

                        changed = true;
                        break;
                    }
                }
            }

            return true;
        }

        bool _10search(int[] chosen, bool[] removed, bool[] halfUsed)
        {
            if (!_10propagate(chosen, removed, halfUsed))
            {
                return false;
            }

            int pick = -1;
            int best = int.MaxValue;

            for (int d = 0; d < n; ++d)
            {
                if (chosen[d] != -1)
                {
                    continue;
                }

                int count = 0;

                foreach (int e in detailEdges[d])
                {
                    if (!removed[e])
                    {
                        ++count;
                    }
                }

                if (count < best)
                {
                    best = count;
                    pick = d;
                }
            }

            if (pick == -1)
            {
                return true;
            }

            foreach (int e in detailEdges[pick])
            {
                if (removed[e])
                {
                    continue;
                }

                int[] nextChosen = (int[])chosen.Clone();
                bool[] nextRemoved = (bool[])removed.Clone();
                bool[] nextHalfUsed = (bool[])halfUsed.Clone();
                int u = edgeU[e];
                int v = edgeV[e];
                nextChosen[pick] = e;
                nextHalfUsed[u] = true;
                nextHalfUsed[v] = true;

                foreach (int x in detailEdges[pick])
                {
                    nextRemoved[x] = true;
                }

                foreach (int x in halfEdges[u])
                {
                    nextRemoved[x] = true;
                }

                foreach (int x in halfEdges[v])
                {
                    nextRemoved[x] = true;
                }

                if (_10search(nextChosen, nextRemoved, nextHalfUsed))
                {
                    Array.Copy(nextChosen, chosen, n);
                    return true;
                }
            }

            return false;
        }

        int[] chosen = new int[n];

        for (int i = 0; i < n; ++i)
        {
            chosen[i] = -1;
        }

        bool[] removed = new bool[edgeCount];
        bool[] halfUsed = new bool[halfCount];
        _10search(chosen, removed, halfUsed);
        string result = "";

        for (int d = 0; d < n; ++d)
        {
            if (d > 0)
            {
                result += Environment.NewLine;
            }

            int e = chosen[d];
            result += $"{edgeU[e] + 1} {edgeV[e] + 1}";
        }

        return result;
    }
}
