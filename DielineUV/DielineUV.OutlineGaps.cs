using System;
using System.Collections.Generic;

namespace DielineUV
{
    // Each open curve has two endpoints, at indexes 2*i and 2*i+1.
    internal static class OutlineGaps
    {
        internal const double DefaultMillimeters = 1.0;
        internal const double MaximumMillimeters = 5.0;

        internal static List<int[]> FindCycles(double[] x, double[] y, double maxGap)
        {
            var cycles = new List<int[]>();
            if (!(maxGap > 0) || x.Length == 0) return cycles;
            int[] partners = new int[x.Length];
            for (int i = 0; i < partners.Length; i++) partners[i] = -1;
            double limit = maxGap * maxGap * (1 + 1e-9);
            for (int i = 0; i < x.Length; i++)
                for (int j = i + 1; j < x.Length; j++)
                {
                    double dx = x[i] - x[j], dy = y[i] - y[j];
                    if (dx * dx + dy * dy > limit) continue;
                    // Multiple endpoints in reach leave an ambiguous cut junction.
                    partners[i] = partners[i] == -1 ? j : -2;
                    partners[j] = partners[j] == -1 ? i : -2;
                }

            var visited = new bool[x.Length / 2];
            for (int start = 0; start < x.Length; start += 2)
            {
                if (visited[start / 2]) continue;
                var cycle = new List<int>();
                int entry = start;
                while (!visited[entry / 2])
                {
                    visited[entry / 2] = true;
                    cycle.Add(entry);
                    int exit = entry ^ 1;
                    int next = partners[exit];
                    if (next < 0 || partners[next] != exit) break;
                    if (next == start)
                    {
                        cycles.Add(cycle.ToArray());
                        break;
                    }
                    entry = next;
                }
            }
            return cycles;
        }
    }
}
