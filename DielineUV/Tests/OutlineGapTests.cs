using System;
using System.Linq;
using DielineUV;

internal static class OutlineGapTests
{
    internal static void Run()
    {
        Check(1, 1, (0.15, 0), (20, 0), (20.3, 0), (-0.15, 0));
        Check(1, 1, (0.15, 0), (-0.15, 0));
        Check(0, 0, (0.15, 0), (-0.15, 0));
        Check(0.29, 0, (0.15, 0), (-0.15, 0));
        Check(0.30, 1, (0.15, 0), (-0.15, 0));
        // Turn the second segment around, and leave gaps at corners.
        Check(1, 1, (0, .15), (20, .15), (0, -.15), (20, -.15));
        // Neighboring fragments must not be used when their endpoints compete for a gap.
        Check(1, 0, (0, 0), (.3, 0), (.55, 0), (.85, 0));
        Check(1, 0, (0, 0), (20, 0), (20.25, 0), (30, 0));
        Check(1, 2, (0, 0), (.4, 0), (200, 200), (200.4, 200));
        // .01 in is smaller than the physical 1 mm tolerance in an inch model.
        Check(1 / 25.4, 1, (2.01, 2), (2, 2));
        Console.WriteLine("Outline gap checks passed: 10");
    }

    private static void Check(double maxGap, int expectedCount, params (double X, double Y)[] endpoints)
    {
        var cycles = OutlineGaps.FindCycles(endpoints.Select(p => p.X).ToArray(),
            endpoints.Select(p => p.Y).ToArray(), maxGap);
        if (cycles.Count != expectedCount) throw new Exception("Unexpected outline cycle count: " + cycles.Count);
        foreach (var cycle in cycles)
            for (int i = 0; i < cycle.Length; i++)
            {
                var end = endpoints[cycle[i] ^ 1];
                var next = endpoints[cycle[(i + 1) % cycle.Length]];
                double dx = end.X - next.X, dy = end.Y - next.Y;
                if (Math.Sqrt(dx * dx + dy * dy) > maxGap * (1 + 1e-9))
                    throw new Exception("Unexpected gap in outline cycle");
            }
    }
}
