using System.Text;

namespace TextTest.Tutorial.Minesweeper;

/// <summary>
/// A rectangular minefield. Each square is either a mine, or the number of mines next to it: its clue.
/// </summary>
public class Minefield(int height, int width)
{
    private const int Mine = -1;

    private readonly int[,] _squares = new int[height, width];

    public int Height => height;
    public int Width => width;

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

    /// <returns>One line of text per row: '*' for a mine, otherwise the number of mines next to the square.</returns>
    public IEnumerable<string> GetClues()
    {
        for (var row = 0; row < height; row++)
        {
            var line = new StringBuilder(width);
            for (var column = 0; column < width; column++)
            {
                var square = _squares[row, column];
                line.Append(square == Mine ? "*" : square.ToString());
            }
            yield return line.ToString();
        }
    }

    private bool IsInside(int row, int column) => row >= 0 && row < height && column >= 0 && column < width;
}
