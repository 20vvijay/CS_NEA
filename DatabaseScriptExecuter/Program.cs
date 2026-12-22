namespace DatabaseScriptExecuter;

/// <summary>
/// Builds the StockRoute database from the numbered scripts under src/SQL.
/// </summary>
internal static class Program
{
    private const string CreateFolder = "Create Tables";
    private const string DropFolder = "Drop Tables";
    private const string InsertFolder = "Insert Data";

    private static async Task<int> Main(string[] args)
    {
        var command = args.FirstOrDefault()?.ToLowerInvariant();

        if (command is null or "--help" or "-h" or "help")
        {
            PrintUsage();
            return command is null ? 1 : 0;
        }

        try
        {
            var settings = DatabaseSettings.Load(
                Path.Combine(AppContext.BaseDirectory, "appsettings.json"));

            var runner = new ScriptRunner(settings);

            switch (command)
            {
                case "validate":
                    runner.Validate([CreateFolder, DropFolder, InsertFolder]);
                    return 0;

                case "create":
                    Announce(settings);
                    await runner.RunFolderAsync(CreateFolder, CancellationToken.None);
                    return 0;

                case "insert":
                    Announce(settings);
                    await runner.RunFolderAsync(InsertFolder, CancellationToken.None);
                    return 0;

                case "drop":
                    Announce(settings);
                    await runner.RunFolderAsync(DropFolder, CancellationToken.None);
                    return 0;

                case "rebuild":
                    Announce(settings);
                    await runner.RunFolderAsync(DropFolder, CancellationToken.None);
                    await runner.RunFolderAsync(CreateFolder, CancellationToken.None);
                    await runner.RunFolderAsync(InsertFolder, CancellationToken.None);
                    return 0;

                default:
                    Console.Error.WriteLine($"Unknown command '{command}'.");
                    PrintUsage();
                    return 1;
            }
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine();
            Console.Error.WriteLine($"Failed: {exception.Message}");
            return 2;
        }
    }

    private static void Announce(DatabaseSettings settings)
    {
        Console.WriteLine($"Target: {settings.Describe()}");
        Console.WriteLine($"Scripts: {Path.GetFullPath(settings.ScriptRoot)}");
        Console.WriteLine();
    }

    private static void PrintUsage()
    {
        Console.WriteLine(
            """
            DatabaseScriptExecuter - builds the StockRoute database.

            Usage:
              DatabaseScriptExecuter <command>

            Commands:
              validate   List the scripts and check their numbering. Connects to nothing.
              create     Run every script in "Create Tables", in number order.
              insert     Run every script in "Insert Data", in number order.
              drop       Run every script in "Drop Tables", which is the reverse order.
              rebuild    drop, then create, then insert.

            The password is read from the STOCKROUTE_DB_PASSWORD environment variable,
            never from a file. Set it for the current shell only:

              $env:STOCKROUTE_DB_PASSWORD = '<the password>'

            Every script is idempotent, so any command can safely be run twice.
            """);
    }
}
