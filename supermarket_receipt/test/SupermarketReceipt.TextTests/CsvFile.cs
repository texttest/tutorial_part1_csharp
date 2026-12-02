namespace TextTest.Tutorial.Supermarket;

/// <summary>
/// Reads simple csv files: a first line of column names, then one row per line, with the values
/// separated by commas. Values can't contain commas or quotes.
/// </summary>
public static class CsvFile
{
    /// <returns>The file's rows, without blank lines. None if the file doesn't exist.</returns>
    public static IEnumerable<CsvRow> ReadRows(string fileName)
    {
        if (!File.Exists(fileName))
        {
            yield break;
        }
        var lines = File.ReadAllLines(fileName);
        var columns = lines[0].Split(',', StringSplitOptions.TrimEntries);
        foreach (var line in lines.Skip(1).Where(line => !string.IsNullOrWhiteSpace(line)))
        {
            var values = line.Split(',', StringSplitOptions.TrimEntries);
            yield return new CsvRow(fileName, columns.Zip(values).ToDictionary(column => column.First, column => column.Second));
        }
    }
}
