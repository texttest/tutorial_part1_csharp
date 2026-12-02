namespace TextTest.Tutorial.AcmeService;

/// <summary>
/// Starts the Acme Service, logging its progress to standard output.
/// </summary>
public static class AcmeService
{
    public static void Main()
    {
        Log("Initializing Acme Service ...");
        Thread.Sleep(250);
        Log("Setting up x y and z");
        Thread.Sleep(250);
        Log("Running self checks");
        Thread.Sleep(100);
        Log("Acme Service Started! process_id=" + Environment.ProcessId);
        Log("Ready to accept connections");
    }

    /// <summary>
    /// Logs a message to standard output, after the time it was logged,
    /// e.g. "2022-08-04 14:32:56,920 Running self checks".
    /// </summary>
    private static void Log(string message)
    {
        Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss,fff} {message}");
    }
}
