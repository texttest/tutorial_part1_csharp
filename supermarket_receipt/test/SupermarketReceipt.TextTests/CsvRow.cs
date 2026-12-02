using System.Globalization;

namespace TextTest.Tutorial.Supermarket;

/// <summary>One row of a csv file: its values, by column name.</summary>
public class CsvRow(string fileName, Dictionary<string, string> values)
{
    public string this[string column] =>
        values.TryGetValue(column, out var value)
            ? value
            : throw new ArgumentException($"No value for '{column}' in a row of {fileName}");

    /// <summary>A number, written with '.' before any decimals, e.g. 2.5</summary>
    public double Number(string column) => double.Parse(this[column], CultureInfo.InvariantCulture);

    /// <summary>One of the values of an enum, by its name, e.g. Kilo for a ProductUnit</summary>
    public T Enum<T>(string column) where T : struct, Enum => System.Enum.Parse<T>(this[column]);
}
