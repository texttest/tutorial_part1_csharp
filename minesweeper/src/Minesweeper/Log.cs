namespace TextTest.Tutorial.Minesweeper;

/// <summary>
/// Logs what the program is doing to a file, while <see cref="ToFile"/>'s result is open.
/// Each line is the milliseconds part of the time, then the message.
/// </summary>
public static class Log
{
    private static StreamWriter? _file;

    /// <summary>Appends to the file, creating it if it doesn't exist, until the result is disposed.</summary>
    public static IDisposable ToFile(string path)
    {
        var file = new StreamWriter(path, append: true) { AutoFlush = true };
        _file = file;
        return file;
    }

    public static void Info(string message)
    {
        _file?.WriteLine($"{DateTime.Now.Millisecond} {message}");
    }
}
