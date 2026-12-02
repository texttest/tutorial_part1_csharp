namespace TextTest.Tutorial.Minesweeper;

/// <summary>
/// Reads minefields one at a time. Each starts with a line giving its height and width, followed by
/// one line per row, where '*' is a mine. A line "0 0" ends the input.
/// </summary>
public class MinefieldReader
{
    private readonly TextReader _input;

    public MinefieldReader(TextReader input)
    {
        _input = input;
    }

    /// <returns>the next minefield, or null when the input has ended.</returns>
    public Minefield? ReadNext()
    {
        var shape = _input.ReadLine();
        if (shape == null || shape.Trim() == "0 0")
        {
            return null;
        }
        var dimensions = shape.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var height = int.Parse(dimensions[0]);
        var width = int.Parse(dimensions[1]);
        Log.Info($"found minefield with shape ({height}, {width})");

        var field = new Minefield(height, width);
        for (var row = 0; row < height; row++)
        {
            var line = _input.ReadLine();
            if (line == null)
            {
                return null;
            }
            PlaceMines(field, row, line);
        }
        return field;
    }

    private static void PlaceMines(Minefield field, int row, string line)
    {
        var columns = Math.Min(line.Length, field.Width);
        for (var column = 0; column < columns; column++)
        {
            if (line[column] == '*')
            {
                Log.Info($"found mine at ({row}, {column})");
                field.PlaceMine(row, column);
            }
        }
    }
}
