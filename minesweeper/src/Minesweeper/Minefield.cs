namespace TextTest.Tutorial.Minesweeper;

/// <summary>
/// A rectangular minefield. Each square is either a mine, or the number of mines next to it: its clue.
/// </summary>
public class Minefield
{
    private const int Mine = -1;

    private readonly int[,] _squares;

    public Minefield(int height, int width)
    {
        Height = height;
        Width = width;
        _squares = new int[height, width];
    }

    public int Height { get; }
    public int Width { get; }

    public void PlaceMine(int row, int column)
    {
        _squares[row, column] = Mine;
        for (var r = row - 1; r <= row + 1; r++)
        {
            for (var c = column - 1; c <= column + 1; c++)
            {
                if (IsInside(r, c) && _squares[r, c] != Mine)
                {
                    _squares[r, c]++;
                }
            }
        }
    }

    /// <returns>one line of text per row: '*' for a mine, otherwise the number of mines next to the square.</returns>
    public List<string> GetClues()
    {
        var rows = new List<string>(Height);
        for (var row = 0; row < Height; row++)
        {
            var line = new System.Text.StringBuilder(Width);
            for (var column = 0; column < Width; column++)
            {
                var square = _squares[row, column];
                line.Append(square == Mine ? "*" : square.ToString());
            }
            rows.Add(line.ToString());
        }
        return rows;
    }

    private bool IsInside(int row, int column)
    {
        return row >= 0 && row < Height && column >= 0 && column < Width;
    }
}
