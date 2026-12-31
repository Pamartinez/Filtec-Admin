namespace Filtec.Data.Json.Store;

/// <summary>Invented catalogue and one <c>admin</c> / <c>admin</c> login, for a fresh checkout.</summary>
internal static class SampleData
{
    private const string Prefix = "SampleData.";

    /// <summary>Does nothing when the folder already holds any JSON file, so real data is never overwritten.</summary>
    public static void CopyIfEmpty(string folder)
    {
        Directory.CreateDirectory(folder);
        if (Directory.EnumerateFiles(folder, "*.json").Any()) return;

        var assembly = typeof(SampleData).Assembly;
        foreach (var name in assembly.GetManifestResourceNames().Where(n => n.StartsWith(Prefix)))
        {
            using var source = assembly.GetManifestResourceStream(name)!;
            using var target = File.Create(Path.Combine(folder, name[Prefix.Length..]));
            source.CopyTo(target);
        }
    }
}
