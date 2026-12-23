using System.Diagnostics;
using Microsoft.Extensions.Options;
using MySqlConnector;

namespace DatabaseScriptExecuter;

/// <summary>
/// Runs a folder of scripts against the database, in number order, on one
/// connection. Each file is sent as a single batch, so a file either applies
/// or it does not - which is why every script is written to be idempotent
/// (CREATE TABLE IF NOT EXISTS, DROP ... IF EXISTS, INSERT IGNORE) and can be
/// re-run after a failure without having to work out how far it got.
/// </summary>
internal sealed class ScriptRunner
{
    private readonly DatabaseSettings _settings;

    public ScriptRunner(IOptions<DatabaseSettings> options) => _settings = options.Value;

    /// <summary>
    /// Says which database and scripts are about to be used, before anything runs.
    /// </summary>
    public void Announce()
    {
        Console.WriteLine($"Target: {_settings.Describe()}");
        Console.WriteLine($"Scripts: {Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, _settings.ScriptRoot))}");
        Console.WriteLine();
    }

    public async Task<int> RunFolderAsync(string folderName, CancellationToken cancellationToken)
    {
        var folderPath = ResolveFolder(folderName);
        var scripts = SqlScript.ReadFolder(folderPath);

        Console.WriteLine($"{folderName}: {scripts.Count} script(s)");

        if (scripts.Count == 0)
        {
            return 0;
        }

        await using var connection = new MySqlConnection(_settings.BuildConnectionString());
        await connection.OpenAsync(cancellationToken);

        var stopwatch = Stopwatch.StartNew();

        foreach (var script in scripts)
        {
            await RunScriptAsync(connection, script, cancellationToken);
        }

        stopwatch.Stop();
        Console.WriteLine($"{folderName}: done in {stopwatch.ElapsedMilliseconds} ms");

        return scripts.Count;
    }

    private static async Task RunScriptAsync(
        MySqlConnection connection,
        SqlScript script,
        CancellationToken cancellationToken)
    {
        var sql = script.ReadText();

        if (string.IsNullOrWhiteSpace(sql))
        {
            Console.WriteLine($"  {script.FileName,-46} skipped (empty)");
            return;
        }

        await using var command = new MySqlCommand(sql, connection);

        try
        {
            var affected = await command.ExecuteNonQueryAsync(cancellationToken);
            var rows = affected < 0 ? string.Empty : $" ({affected} row(s))";
            Console.WriteLine($"  {script.FileName,-46} ok{rows}");
        }
        catch (MySqlException exception)
        {
            // Name the file. A bare MySQL error number is close to useless when
            // forty-eight scripts have just gone past.
            throw new InvalidOperationException(
                $"{script.FileName} failed: {exception.Message}", exception);
        }
    }

    /// <summary>
    /// Checks the script folders without connecting to anything, so a naming or
    /// ordering mistake can be caught before it is aimed at a real database.
    /// </summary>
    public void Validate(IEnumerable<string> folderNames)
    {
        foreach (var folderName in folderNames)
        {
            var folderPath = ResolveFolder(folderName);
            var scripts = SqlScript.ReadFolder(folderPath);

            Console.WriteLine($"{folderName}: {scripts.Count} script(s), numbered " +
                              $"{scripts.FirstOrDefault()?.Number:000} to {scripts.LastOrDefault()?.Number:000}");

            foreach (var script in scripts)
            {
                Console.WriteLine($"  {script.FileName}");
            }
        }
    }

    /// <summary>
    /// Resolves a script folder against the executable rather than the working
    /// directory, so the tool behaves the same whether it is started by
    /// "dotnet run" or by running the built exe from somewhere else.
    /// </summary>
    private string ResolveFolder(string folderName) =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, _settings.ScriptRoot, folderName));
}
