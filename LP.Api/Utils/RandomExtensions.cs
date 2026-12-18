namespace LP;

public static class RandomExtensions
{
    public static TElement RandomElement<TElement>(this Random random, TElement[] elements)
    {
        return elements[random.Next(0, elements.Length)];
    }
    
    /// <summary>
    /// This method returns the Y coordinates of a Gaußian normal distribution => https://en.wikipedia.org/wiki/Normal_distribution
    ///
    /// In layman's terms for mean=0 and standardDeviation=1, almost all datapoints are between x -2.5 and 2.5.
    /// About 94% are between x -2 and 1.
    /// About 70% are between x -1 and 1 
    /// </summary>
    /// <param name="random"></param>
    /// <param name="mean">will shift the bell curve left or right</param>
    /// <param name="standardDeviation">will make the bell curve thinner or thicker (and hence make the maximum X heigher or lower)</param>
    /// <returns></returns>
    public static double NextGaußian(this Random random, double mean = 0, double standardDeviation = 1) {
        var u1 = random.NextDouble();
        var u2 = random.NextDouble();
        var randStdNormal = Math.Sqrt(-2.0f * Math.Log(u1)) * Math.Sin(2.0f * Math.PI * u2);
        return mean + standardDeviation * randStdNormal;
    }
}