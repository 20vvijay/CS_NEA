using MySqlConnector;

namespace DatabaseScriptExecuter;

/// <summary>
/// Where the database is and where the scripts are, bound from the "Database"
/// section of the configuration. The password is kept apart from the rest: it
/// comes from an environment variable, so that no secret is ever written into
/// a file that could be committed.
/// </summary>
internal sealed class DatabaseSettings
{
    public const string SectionName = "Database";

    public const string PasswordVariable = "STOCKROUTE_DB_PASSWORD";

    public string Server { get; init; } = string.Empty;

    public uint Port { get; init; } = 3306;

    public string Database { get; init; } = string.Empty;

    public string UserId { get; init; } = string.Empty;

    public string SslMode { get; init; } = "Preferred";

    public string ScriptRoot { get; init; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Builds the connection string, refusing to if no password was given.
    /// </summary>
    public string BuildConnectionString()
    {
        if (string.IsNullOrEmpty(Password))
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
            Password = Password,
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
}
