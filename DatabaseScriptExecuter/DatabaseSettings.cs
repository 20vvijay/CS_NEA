using System.Text.Json;
using MySqlConnector;

namespace DatabaseScriptExecuter;

/// <summary>
/// Where the database is and where the scripts are. Everything except the
/// password, which is read from an environment variable so that no secret is
/// ever written into a file that could be committed.
/// </summary>
internal sealed class DatabaseSettings
{
    public const string PasswordVariable = "STOCKROUTE_DB_PASSWORD";

    public string Server { get; init; } = " 77.37.35.4";

    public uint Port { get; init; } = 3306;

    public string Database { get; init; } = string.Empty;

    public string UserId { get; init; } = string.Empty;

    public string SslMode { get; init; } = "Preferred";

    public string ScriptRoot { get; init; } = "../src/SQL";

    public static DatabaseSettings Load(string appSettingsPath)
    {
        if (!File.Exists(appSettingsPath))
        {
            throw new FileNotFoundException($"Configuration file not found: {appSettingsPath}");
        }

        using var document = JsonDocument.Parse(File.ReadAllText(appSettingsPath));

        if (!document.RootElement.TryGetProperty("Database", out var section))
        {
            throw new InvalidOperationException(
                $"'{appSettingsPath}' has no \"Database\" section.");
        }

        return section.Deserialize<DatabaseSettings>(JsonOptions)
               ?? throw new InvalidOperationException(
                   $"The \"Database\" section of '{appSettingsPath}' could not be read.");
    }

    /// <summary>
    /// Builds the connection string, taking the password from the environment.
    /// </summary>
    public string BuildConnectionString()
    {
        var password = Environment.GetEnvironmentVariable(PasswordVariable);

        if (string.IsNullOrEmpty(password))
        {
            throw new InvalidOperationException(
                $"The {PasswordVariable} environment variable is not set. " +
                "Set it for the current shell only, so the password is never written to a file.");
        }

        var builder = new MySqlConnectionStringBuilder
        {
            Server = Server,
            Port = Port,
            Database = Database,
            UserID = UserId,
            Password = password,
            SslMode = Enum.Parse<MySqlSslMode>(SslMode, ignoreCase: true),

            // The scripts hold many statements per file and are sent as one batch.
            AllowUserVariables = true,

            // Schema changes on a busy connection are slow; give them room.
            DefaultCommandTimeout = 120
        };

        return builder.ConnectionString;
    }

    /// <summary>
    /// Everything the connection string reveals except the password, for logging.
    /// </summary>
    public string Describe() => $"{UserId}@{Server}:{Port}/{Database}";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
}
