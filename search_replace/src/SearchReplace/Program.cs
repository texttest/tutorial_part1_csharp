// Replaces some text with other text in a file. Shows the changes with 'diff', and asks before
// changing the file.

using System.Diagnostics;

string[] yesAnswers = ["y", "yes", "Y", "Yes", "YES"];

if (args.Length < 3 || args.Contains("____"))
{
    Console.WriteLine("Usage : SearchReplace <toFind> <toReplace> <file>");
    return;
}
var toFind = args[0];
var toReplace = args[1].Replace("\\n", "\n");
var filePath = Path.GetFullPath(args[2]);

Console.WriteLine($"SearchReplace running at {DateTime.Now:ddMMMHH:mm:ss}");
Console.WriteLine($"Replacing '{toFind}' with '{toReplace}'");
if (!File.Exists(filePath))
{
    Console.WriteLine($"ERROR: there were no files present matching '{filePath}'");
    return;
}
Console.WriteLine($"Replacing in {filePath}");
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
var answer = Console.ReadLine()?.Trim() ?? "";
if (yesAnswers.Contains(answer))
{
    File.Move(newFilePath, filePath, overwrite: true);
}
else
{
    File.Delete(newFilePath);
    Console.WriteLine("Not editing the file.");
}

static void ShowDifferences(string oldFile, string newFile)
{
    Console.Out.Flush();
    // Without redirecting its output, 'diff' prints straight to this program's standard output
    using var diff = Process.Start("diff", [oldFile, newFile]);
    diff.WaitForExit();
}
