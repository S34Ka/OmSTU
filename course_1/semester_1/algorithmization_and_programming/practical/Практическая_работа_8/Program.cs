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

        Console.WriteLine($"{_8(tokens)}");
    }

    static string _8(string[] tokens)
    {
        System.Globalization.CultureInfo culture = System.Globalization.CultureInfo.InvariantCulture;
        double a = double.Parse(tokens[0], culture);
        double b = double.Parse(tokens[1], culture);
        double c = double.Parse(tokens[2], culture);
        double[] start = new double[] { double.Parse(tokens[3], culture), double.Parse(tokens[4], culture), double.Parse(tokens[5], culture) };
        double[] finish = new double[] { double.Parse(tokens[6], culture), double.Parse(tokens[7], culture), double.Parse(tokens[8], culture) };

        double[,] corners = new double[8, 3];

        for (int id = 0; id < 8; ++id)
        {
            corners[id, 0] = (id & 4) != 0 ? a : 0.0;
            corners[id, 1] = (id & 2) != 0 ? b : 0.0;
            corners[id, 2] = (id & 1) != 0 ? c : 0.0;
        }

        int[][] faceVertices = new int[6][];
        faceVertices[0] = new int[] { 0, 4, 6, 2 };
        faceVertices[1] = new int[] { 1, 5, 7, 3 };
        faceVertices[2] = new int[] { 0, 4, 5, 1 };
        faceVertices[3] = new int[] { 2, 6, 7, 3 };
        faceVertices[4] = new int[] { 0, 2, 3, 1 };
        faceVertices[5] = new int[] { 4, 6, 7, 5 };

        bool[,] adjacent = new bool[6, 6];

        for (int i = 0; i < 6; ++i)
        {
            for (int j = 0; j < 6; ++j)
            {
                int shared = 0;

                for (int x = 0; x < 4; ++x)
                {
                    for (int y = 0; y < 4; ++y)
                    {
                        if (faceVertices[i][x] == faceVertices[j][y])
                        {
                            ++shared;
                        }
                    }
                }

                adjacent[i, j] = shared == 2;
            }
        }

        int[] startFaces = new int[6];
        int[] finishFaces = new int[6];
        int startCount = 0;
        int finishCount = 0;

        if (Math.Abs(start[2]) < 1e-9)
        {
            startFaces[startCount] = 0;
            ++startCount;
        }

        if (Math.Abs(start[2] - c) < 1e-9)
        {
            startFaces[startCount] = 1;
            ++startCount;
        }

        if (Math.Abs(start[1]) < 1e-9)
        {
            startFaces[startCount] = 2;
            ++startCount;
        }

        if (Math.Abs(start[1] - b) < 1e-9)
        {
            startFaces[startCount] = 3;
            ++startCount;
        }

        if (Math.Abs(start[0]) < 1e-9)
        {
            startFaces[startCount] = 4;
            ++startCount;
        }

        if (Math.Abs(start[0] - a) < 1e-9)
        {
            startFaces[startCount] = 5;
            ++startCount;
        }

        if (Math.Abs(finish[2]) < 1e-9)
        {
            finishFaces[finishCount] = 0;
            ++finishCount;
        }

        if (Math.Abs(finish[2] - c) < 1e-9)
        {
            finishFaces[finishCount] = 1;
            ++finishCount;
        }

        if (Math.Abs(finish[1]) < 1e-9)
        {
            finishFaces[finishCount] = 2;
            ++finishCount;
        }

        if (Math.Abs(finish[1] - b) < 1e-9)
        {
            finishFaces[finishCount] = 3;
            ++finishCount;
        }

        if (Math.Abs(finish[0]) < 1e-9)
        {
            finishFaces[finishCount] = 4;
            ++finishCount;
        }

        if (Math.Abs(finish[0] - a) < 1e-9)
        {
            finishFaces[finishCount] = 5;
            ++finishCount;
        }

        double best = double.MaxValue;
        double[,,] position = new double[6, 4, 2];
        bool[] used = new bool[6];
        int[] path = new int[6];

        void _8map(int face, double[] point, out double x, out double y)
        {
            int id0 = faceVertices[face][0];
            int id1 = faceVertices[face][1];
            int id3 = faceVertices[face][3];
            double e1x = corners[id1, 0] - corners[id0, 0];
            double e1y = corners[id1, 1] - corners[id0, 1];
            double e1z = corners[id1, 2] - corners[id0, 2];
            double e2x = corners[id3, 0] - corners[id0, 0];
            double e2y = corners[id3, 1] - corners[id0, 1];
            double e2z = corners[id3, 2] - corners[id0, 2];
            double wx = point[0] - corners[id0, 0];
            double wy = point[1] - corners[id0, 1];
            double wz = point[2] - corners[id0, 2];
            double s = (wx * e1x + wy * e1y + wz * e1z) / (e1x * e1x + e1y * e1y + e1z * e1z);
            double t = (wx * e2x + wy * e2y + wz * e2z) / (e2x * e2x + e2y * e2y + e2z * e2z);
            x = position[face, 0, 0] + s * (position[face, 1, 0] - position[face, 0, 0]) + t * (position[face, 3, 0] - position[face, 0, 0]);
            y = position[face, 0, 1] + s * (position[face, 1, 1] - position[face, 0, 1]) + t * (position[face, 3, 1] - position[face, 0, 1]);
        }

        void _8unfold(int previous, int next)
        {
            int[] shared = new int[2];
            int sharedCount = 0;

            for (int i = 0; i < 4; ++i)
            {
                for (int j = 0; j < 4; ++j)
                {
                    if (faceVertices[previous][i] == faceVertices[next][j])
                    {
                        shared[sharedCount] = faceVertices[previous][i];
                        ++sharedCount;
                        break;
                    }
                }
            }

            int e0 = -1;

            for (int i = 0; i < 4; ++i)
            {
                int u = faceVertices[next][i];
                int v = faceVertices[next][(i + 1) % 4];

                if ((u == shared[0] || u == shared[1]) && (v == shared[0] || v == shared[1]))
                {
                    e0 = i;
                    break;
                }
            }

            int e1 = (e0 + 1) % 4;
            int o0 = (e1 + 1) % 4;
            int o1 = (e0 + 3) % 4;
            int previousIndex0 = -1;
            int previousIndex1 = -1;

            for (int i = 0; i < 4; ++i)
            {
                if (faceVertices[previous][i] == faceVertices[next][e0])
                {
                    previousIndex0 = i;
                }

                if (faceVertices[previous][i] == faceVertices[next][e1])
                {
                    previousIndex1 = i;
                }
            }

            double x0 = position[previous, previousIndex0, 0];
            double y0 = position[previous, previousIndex0, 1];
            double x1 = position[previous, previousIndex1, 0];
            double y1 = position[previous, previousIndex1, 1];
            position[next, e0, 0] = x0;
            position[next, e0, 1] = y0;
            position[next, e1, 0] = x1;
            position[next, e1, 1] = y1;

            double centerX = 0.0;
            double centerY = 0.0;

            for (int i = 0; i < 4; ++i)
            {
                centerX += position[previous, i, 0];
                centerY += position[previous, i, 1];
            }

            centerX /= 4.0;
            centerY /= 4.0;

            double dx = x1 - x0;
            double dy = y1 - y0;
            double edgeLength = Math.Sqrt(dx * dx + dy * dy);
            double nx = -dy / edgeLength;
            double ny = dx / edgeLength;
            double side = (centerX - (x0 + x1) / 2.0) * nx + (centerY - (y0 + y1) / 2.0) * ny;
            double sign = side > 0.0 ? -1.0 : 1.0;
            int vertexE1 = faceVertices[next][e1];
            int vertexO0 = faceVertices[next][o0];
            double hx = corners[vertexO0, 0] - corners[vertexE1, 0];
            double hy = corners[vertexO0, 1] - corners[vertexE1, 1];
            double hz = corners[vertexO0, 2] - corners[vertexE1, 2];
            double height = Math.Sqrt(hx * hx + hy * hy + hz * hz);
            double ox = nx * height * sign;
            double oy = ny * height * sign;
            position[next, o0, 0] = x1 + ox;
            position[next, o0, 1] = y1 + oy;
            position[next, o1, 0] = x0 + ox;
            position[next, o1, 1] = y0 + oy;
        }

        void _8evaluate(int depth)
        {
            int firstFace = path[0];
            int lastFace = path[depth - 1];
            int fixedAxis = firstFace <= 1 ? 2 : (firstFace <= 3 ? 1 : 0);

            for (int i = 0; i < 4; ++i)
            {
                int id = faceVertices[firstFace][i];

                if (fixedAxis == 2)
                {
                    position[firstFace, i, 0] = corners[id, 0];
                    position[firstFace, i, 1] = corners[id, 1];
                }
                else if (fixedAxis == 1)
                {
                    position[firstFace, i, 0] = corners[id, 0];
                    position[firstFace, i, 1] = corners[id, 2];
                }
                else
                {
                    position[firstFace, i, 0] = corners[id, 1];
                    position[firstFace, i, 1] = corners[id, 2];
                }
            }

            for (int i = 1; i < depth; ++i)
            {
                _8unfold(path[i - 1], path[i]);
            }

            double sx;
            double sy;
            double fx;
            double fy;
            _8map(firstFace, start, out sx, out sy);
            _8map(lastFace, finish, out fx, out fy);

            double[] low = new double[depth];
            double[] high = new double[depth];
            bool valid = true;

            for (int i = 0; i < depth; ++i)
            {
                int face = path[i];
                double centerX = 0.0;
                double centerY = 0.0;

                for (int k = 0; k < 4; ++k)
                {
                    centerX += position[face, k, 0];
                    centerY += position[face, k, 1];
                }

                centerX /= 4.0;
                centerY /= 4.0;
                double lo = 0.0;
                double hi = 1.0;

                for (int k = 0; k < 4; ++k)
                {
                    int nextK = (k + 1) % 4;
                    double ax = position[face, k, 0];
                    double ay = position[face, k, 1];
                    double bx = position[face, nextK, 0];
                    double by = position[face, nextK, 1];
                    double ex = bx - ax;
                    double ey = by - ay;
                    double side = ex * (centerY - ay) - ey * (centerX - ax);
                    double directionSign = side >= 0.0 ? 1.0 : -1.0;
                    double c0 = directionSign * (ex * (sy - ay) - ey * (sx - ax));
                    double c1 = directionSign * (ex * (fy - sy) - ey * (fx - sx));

                    if (Math.Abs(c1) < 1e-12)
                    {
                        if (c0 < -1e-9)
                        {
                            valid = false;
                            break;
                        }
                    }
                    else
                    {
                        double t = -c0 / c1;

                        if (c1 > 0.0)
                        {
                            if (t > lo)
                            {
                                lo = t;
                            }
                        }
                        else
                        {
                            if (t < hi)
                            {
                                hi = t;
                            }
                        }
                    }
                }

                if (!valid || lo > hi + 1e-9 || hi < -1e-9 || lo > 1.0 + 1e-9)
                {
                    valid = false;
                    break;
                }

                if (lo < 0.0)
                {
                    lo = 0.0;
                }

                if (hi > 1.0)
                {
                    hi = 1.0;
                }

                if (lo > hi + 1e-9)
                {
                    valid = false;
                    break;
                }

                low[i] = lo;
                high[i] = hi;
            }

            if (valid && (low[0] > 1e-7 || high[depth - 1] < 1.0 - 1e-7))
            {
                valid = false;
            }

            double current = 0.0;

            for (int i = 0; i < depth - 1 && valid; ++i)
            {
                double left = Math.Max(current, Math.Max(low[i], low[i + 1]));
                double right = Math.Min(high[i], high[i + 1]);

                if (left > right + 1e-8)
                {
                    valid = false;
                }
                else
                {
                    current = left;
                }
            }

            if (valid)
            {
                double dx = fx - sx;
                double dy = fy - sy;
                double distance = Math.Sqrt(dx * dx + dy * dy);

                if (distance < best)
                {
                    best = distance;
                }
            }
        }

        void _8dfs(int currentFace, int depth, int targetFace)
        {
            if (currentFace == targetFace)
            {
                _8evaluate(depth);
                return;
            }

            if (depth >= 6)
            {
                return;
            }

            for (int nextFace = 0; nextFace < 6; ++nextFace)
            {
                if (!adjacent[currentFace, nextFace] || used[nextFace])
                {
                    continue;
                }

                used[nextFace] = true;
                path[depth] = nextFace;
                _8dfs(nextFace, depth + 1, targetFace);
                used[nextFace] = false;
            }
        }

        for (int si = 0; si < startCount; ++si)
        {
            for (int fi = 0; fi < finishCount; ++fi)
            {
                for (int i = 0; i < 6; ++i)
                {
                    used[i] = false;
                }

                int firstFace = startFaces[si];
                int lastFace = finishFaces[fi];
                used[firstFace] = true;
                path[0] = firstFace;
                _8dfs(firstFace, 1, lastFace);
                used[firstFace] = false;
            }
        }

        return best.ToString("F3", culture);
    }
}
