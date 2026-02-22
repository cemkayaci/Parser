namespace Parser.Extensions;

public static class ListExtensions
{
    public static bool ContainsDuplicates<T>(this List<T> enumerable)
    {
        var knownKeys = new HashSet<T>();
        return enumerable.Any(item => !knownKeys.Add(item));
    }
}