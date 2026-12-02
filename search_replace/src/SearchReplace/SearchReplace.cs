using System.Diagnostics;

namespace TextTest.Tutorial.SearchReplace;

/// <summary>
/// Replaces some text with other text in a file. Shows the changes with 'diff', and asks before
/// changing the file.
/// </summary>
public static class SearchReplace
{
    private const string TimeFormat = "ddMMMHH:mm:ss";
    private static readonly string[] YesAnswers = ["y", "yes", "Y", "Yes", "YES"];

    public static void Main(string[] args)
    {
        if (args.Length < 3 || args.Contains("____"))
        {
            Console.WriteLine("Usage : SearchReplace <toFind> <toReplace> <file>");
            return;
        }
        var toFind = args[0];
        var toReplace = args[1].Replace("\\n", "\n");
        SearchAndReplace(toFind, toReplace, args[2]);
    }

    private static void SearchAndReplace(string toFind, string toReplace, string fileName)
    {
        var filePath = Path.GetFullPath(fileName);
        Console.WriteLine("SearchReplace running at " + DateTime.Now.ToString(TimeFormat));
        Console.WriteLine("Replacing '" + toFind + "' with '" + toReplace + "'");
        if (!File.Exists(filePath))
        {
            Console.WriteLine("ERROR: there were no files present matching '" + filePath + "'");
            return;
        }
        Console.WriteLine("Replacing in " + filePath);
        var oldText = File.ReadAllText(filePath);
        var newText = oldText.Replace(toFind, toReplace);
        if (newText == oldText)
        {
            return;
        }
        var newFilePath = filePath + ".new";
        File.WriteAllText(newFilePath, newText);
        ShowDifferences(filePath, newFilePath);
        Console.WriteLine("OK to commit?");
        if (YesAnswers.Contains(ReadAnswer()))
        {
            File.Move(newFilePath, filePath, overwrite: true);
        }
        else
        {
            File.Delete(newFilePath);
            Console.WriteLine("Not editing the file.");
        }
    }

    private static void ShowDifferences(string oldFile, string newFile)
    {
        Console.Out.Flush();
        // Not redirecting its input and output, 'diff' prints straight to this program's standard output
        var diff = new ProcessStartInfo("diff") { UseShellExecute = false };
        diff.ArgumentList.Add(oldFile);
        diff.ArgumentList.Add(newFile);
        using var process = Process.Start(diff)!;
        process.WaitForExit();
    }

    private static string ReadAnswer()
    {
        return Console.ReadLine()?.Trim() ?? "";
    }
}
