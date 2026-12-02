using System.IO.Compression;

namespace TextTest.Tutorial.LogDump;

/// <summary>
/// Prints the name and size of each file in a zip archive, such as the one LogDump makes.
/// </summary>
public static class ReadDump
{
    public static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("usage: ReadDump <zip file>");
            return 1;
        }
        var dumpName = args[0];
        Console.WriteLine("found dump: " + dumpName);
        using var dump = ZipFile.OpenRead(dumpName);
        Console.WriteLine("name size");
        foreach (var entry in dump.Entries)
        {
            Console.WriteLine(entry.FullName + " " + entry.Length);
        }
        return 0;
    }
}
