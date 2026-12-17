internal static class YearFiles
{
    internal static Task<string[]> FindAsync(string folder, int year)
    {
        return Task.Run(() => new DirectoryInfo(folder).EnumerateFiles()
            .Where(file => file.CreationTime.Year == year)
            .OrderBy(file => file.Name, StringComparer.CurrentCultureIgnoreCase)
            .Select(file => $"{file.Name} | {file.CreationTime:dd.MM.yyyy HH:mm:ss} | {file.Length:N0} байт")
            .ToArray());
    }
}
