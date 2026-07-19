namespace ModelClasses;

public static class HarmonicPercussiveSeparator
{
    public static double[,] KeepHarmonicContent(double[,] cqt)
    {
        var timeSteps = cqt.GetLength(0);
        var bins = cqt.GetLength(1);
        var result = new double[timeSteps, bins];

        for (var t = 0; t < timeSteps; t++)
        {
            for (var b = 0; b < bins; b++)
            {
                var temporal = MedianAroundTime(cqt, t, b, radius: 2);
                var spectral = MedianAroundBin(cqt, t, b, radius: 2);
                result[t, b] = temporal >= spectral ? cqt[t, b] : cqt[t, b] * 0.65;
            }
        }

        return result;
    }

    private static double MedianAroundTime(double[,] values, int t, int b, int radius)
    {
        Span<double> scratch = stackalloc double[radius * 2 + 1];
        var count = 0;
        for (var dt = -radius; dt <= radius; dt++)
        {
            var tt = t + dt;
            if (tt >= 0 && tt < values.GetLength(0))
                scratch[count++] = values[tt, b];
        }
        scratch[..count].Sort();
        return scratch[count / 2];
    }

    private static double MedianAroundBin(double[,] values, int t, int b, int radius)
    {
        Span<double> scratch = stackalloc double[radius * 2 + 1];
        var count = 0;
        for (var db = -radius; db <= radius; db++)
        {
            var bb = b + db;
            if (bb >= 0 && bb < values.GetLength(1))
                scratch[count++] = values[t, bb];
        }
        scratch[..count].Sort();
        return scratch[count / 2];
    }
}
