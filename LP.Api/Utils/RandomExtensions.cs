namespace LP;

public static class RandomExtensions
{
    public static TElement RandomElement<TElement>(this Random random, TElement[] elements)
    {
        return elements[random.Next(0, elements.Length)];
    }
}