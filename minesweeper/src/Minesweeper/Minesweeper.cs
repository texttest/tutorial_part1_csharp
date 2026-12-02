namespace TextTest.Tutorial.Minesweeper;

/// <summary>
/// Reads minefields from standard input and writes the clues for each one to standard output.
/// </summary>
public static class Minesweeper
{
    private const string HelpText = """
        Input minefields to standard input, this program will write the corresponding 'clues' to standard output.

        Several minefields may be input in this format:

        4 4
        *...
        ....
        .*..
        ....
        3 5
        **...
        .....
        .*...
        0 0
        """;

    public static void Main(string[] args)
    {
        if (args.Contains("--help"))
        {
            Console.WriteLine(HelpText);
            Console.WriteLine();
            return;
        }
        Log.OpenFile("minesweeper.log");
        try
        {
            WriteClues(new MinefieldReader(Console.In), Console.Out);
        }
        finally
        {
            Log.Close();
        }
    }

    public static void WriteClues(MinefieldReader reader, TextWriter output)
    {
        var fieldNumber = 0;
        Minefield? field;
        while ((field = reader.ReadNext()) != null)
        {
            fieldNumber++;
            if (fieldNumber > 1)
            {
                output.WriteLine();
            }
            output.WriteLine($"Field #{fieldNumber}:");
            foreach (var clue in field.GetClues())
            {
                output.WriteLine(clue);
            }
        }
    }
}
