using System.IO.Compression;
using System.Text.RegularExpressions;

namespace TextTest.Tutorial.LogDump;

/// <summary>
/// Gathers the error logs of all the applications into one archive, 'logs.zip', in the current folder.
/// The logs are in the folder 'logs' in your home directory, unless the environment variable
/// LOG_LOCATION gives another folder.
/// </summary>
public static class LogDump
{
    private static readonly string[] Applications = ["app1", "app2", "app3"];
    private const string Dump = "logs.zip";

    public static void Main()
    {
        Console.Error.WriteLine("about to gather logs");
        var logLocation = FindLogLocation();
        var pathsToCollect = Applications
            .Select(application => Path.Combine(logLocation, application, "errors.log"))
            .ToList();

        Console.Error.WriteLine("about to make zip file of all logs");
        using var dump = new ZipArchive(File.Create(Dump), ZipArchiveMode.Create);
        foreach (var path in pathsToCollect)
        {
            if (File.Exists(path))
            {
                var entryName = EntryName(path);
                Console.Error.WriteLine("adding file " + entryName);
                dump.CreateEntryFromFile(path, entryName);
            }
        }
    }

    private static string FindLogLocation()
    {
        var logLocation = Environment.GetEnvironmentVariable("LOG_LOCATION");
        if (logLocation != null)
        {
            return logLocation;
        }
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "logs");
    }

    /// <summary>
    /// The path inside the archive: the file's path with '/' between folders, and without any
    /// drive letter or leading '/'.
    /// </summary>
    private static string EntryName(string path)
    {
        return Regex.Replace(path.Replace('\\', '/'), "^([A-Za-z]:)?/+", "");
    }
}
