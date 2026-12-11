namespace Icm;

public static class EnumerableExtensions
{
    public static IEnumerable<T> WithoutNulls<T>(this IEnumerable<T?> source)
        where T : class
    {
        foreach (var item in source)
        {
            if (item is { } value)
            {
                yield return value;
            }
        }
    }
}
