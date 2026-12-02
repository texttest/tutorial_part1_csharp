namespace TextTest.Tutorial.Minesweeper;

/// <summary>
/// Logs what the program is doing to a file, once <see cref="OpenFile"/> has been called.
/// Each line is the milliseconds part of the time, then the message.
/// </summary>
public static class Log
{
    private static StreamWriter? _file;

    /// <summary>Appends to the file, creating it if it doesn't exist.</summary>
    public static void OpenFile(string path)
    {
        _file = new StreamWriter(path, append: true) { AutoFlush = true };
    }

    public static void Close()
    {
        _file?.Dispose();
        _file = null;
    }

    public static void Info(string message)
    {
        _file?.WriteLine($"{DateTime.Now.Millisecond} {message}");
    }
}
