using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DatabaseScriptExecuter;

/// <summary>
/// Builds the StockRoute database from the numbered scripts in the SQL folder.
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
            using var host = BuildHost(args);

            // Starting the host makes Ctrl+C cancel the token below, rather than
            // killing the process part way through a script.
            await host.StartAsync();
            var stopping = host.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStopping;

            var exitCode = await RunCommandAsync(command, host.Services, stopping);

            await host.StopAsync();
            return exitCode;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine();
            Console.Error.WriteLine($"Failed: {exception.Message}");
            return 2;
        }
    }

    /// <summary>
    /// The host reads its configuration in this order, each overriding the last:
    /// appsettings.json, appsettings.{Environment}.json, environment variables,
    /// then the command line.
    /// </summary>
    private static IHost BuildHost(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,

            // Look for appsettings.json next to the exe. The default is the
            // working directory, which depends on where the tool is started from.
            ContentRootPath = AppContext.BaseDirectory
        });

        builder.Services.AddOptions<DatabaseSettings>()
            .Bind(builder.Configuration.GetSection(DatabaseSettings.SectionName))
            .Configure(settings =>
                settings.Password = builder.Configuration[DatabaseSettings.PasswordVariable] ?? string.Empty)
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Server)
                            && !string.IsNullOrWhiteSpace(settings.Database)
                            && !string.IsNullOrWhiteSpace(settings.UserId)
                            && !string.IsNullOrWhiteSpace(settings.ScriptRoot),
                $"Server, Database, UserId and ScriptRoot must all be set in the \"{DatabaseSettings.SectionName}\" section of appsettings.json.");

        builder.Services.AddSingleton<ScriptRunner>();

        return builder.Build();
    }

    private static async Task<int> RunCommandAsync(
        string command,
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        var runner = services.GetRequiredService<ScriptRunner>();

        switch (command)
        {
            case "validate":
                runner.Validate([CreateFolder, DropFolder, InsertFolder]);
                return 0;

            case "create":
                runner.Announce();
                await runner.RunFolderAsync(CreateFolder, cancellationToken);
                return 0;

            case "insert":
                runner.Announce();
                await runner.RunFolderAsync(InsertFolder, cancellationToken);
                return 0;

            case "drop":
                runner.Announce();
                await runner.RunFolderAsync(DropFolder, cancellationToken);
                return 0;

            case "rebuild":
                runner.Announce();
                await runner.RunFolderAsync(DropFolder, cancellationToken);
                await runner.RunFolderAsync(CreateFolder, cancellationToken);
                await runner.RunFolderAsync(InsertFolder, cancellationToken);
                return 0;

            default:
                Console.Error.WriteLine($"Unknown command '{command}'.");
                PrintUsage();
                return 1;
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine(
            """
            DatabaseScriptExecuter - builds the StockRoute database.

            Usage:
              DatabaseScriptExecuter <command> [--Database:<setting>=<value>]

            Commands:
              validate   List the scripts and check their numbering. Connects to nothing.
              create     Run every script in "Create Tables", in number order.
              insert     Run every script in "Insert Data", in number order.
              drop       Run every script in "Drop Tables", which is the reverse order.
              rebuild    drop, then create, then insert.

            Settings come from the "Database" section of appsettings.json. Any of them
            can be overridden for one run, for example:

              DatabaseScriptExecuter validate --Database:ScriptRoot=C:\repos\CS_NEA\SQL

            The password is read from the STOCKROUTE_DB_PASSWORD environment variable,
            never from a file. Set it for the current shell only:

              $env:STOCKROUTE_DB_PASSWORD = '<the password>'

            Every script is idempotent, so any command can safely be run twice.
            """);
    }
}
