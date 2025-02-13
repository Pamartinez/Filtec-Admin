namespace Library;

public static class AsyncLinqExtensions
{
    public static async Task<List<T>> ToListAsync<T>(this IEnumerable<T> source)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));

        return await Task.Run(() => source.ToList());
    }
    public static async Task<List<T>> ToListAsync<T>(this Task<IEnumerable<T>> sourceTask)
    {
        if (sourceTask == null) throw new ArgumentNullException(nameof(sourceTask));

        var source = await sourceTask;
        return source.ToList();
    }
}