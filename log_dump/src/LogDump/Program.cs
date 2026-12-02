// Gathers the error logs of all the applications into one archive, 'logs.zip', in the current folder.
// The logs are in the folder 'logs' in your home directory, unless the environment variable
// LOG_LOCATION gives another folder.

using System.IO.Compression;
using System.Text.RegularExpressions;

string[] applications = ["app1", "app2", "app3"];
const string dumpFile = "logs.zip";

Console.Error.WriteLine("about to gather logs");
var logLocation = Environment.GetEnvironmentVariable("LOG_LOCATION")
    ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "logs");
var pathsToCollect = applications.Select(application => Path.Combine(logLocation, application, "errors.log"));

Console.Error.WriteLine("about to make zip file of all logs");
using var dump = new ZipArchive(File.Create(dumpFile), ZipArchiveMode.Create);
foreach (var path in pathsToCollect.Where(File.Exists))
{
    var entryName = EntryName(path);
    Console.Error.WriteLine($"adding file {entryName}");
    dump.CreateEntryFromFile(path, entryName);
}

// The path inside the archive: the file's path with '/' between folders, and without any
// drive letter or leading '/'.
static string EntryName(string path) => Regex.Replace(path.Replace('\\', '/'), "^([A-Za-z]:)?/+", "");
