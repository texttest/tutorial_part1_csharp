// Reads minefields from standard input and writes the clues for each one to standard output.

using TextTest.Tutorial.Minesweeper;

const string helpText = """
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

if (args.Contains("--help"))
{
    Console.WriteLine(helpText);
    Console.WriteLine();
    return;
}

using (Log.ToFile("minesweeper.log"))
{
    WriteClues(new MinefieldReader(Console.In), Console.Out);
}

static void WriteClues(MinefieldReader reader, TextWriter output)
{
    var fieldNumber = 0;
    while (reader.ReadNext() is { } field)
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
