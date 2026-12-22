using System.Text.RegularExpressions;

namespace DatabaseScriptExecuter;

/// <summary>
/// One numbered script file. The number is the running order, and it is the
/// only thing that keeps foreign keys satisfiable: the create set runs 001
/// upwards so a table is always created after everything it references, and
/// the drop set is numbered as the exact reverse.
/// </summary>
internal sealed partial class SqlScript
{
    private SqlScript(int number, string name, string path)
    {
        Number = number;
        Name = name;
        Path = path;
    }

    public int Number { get; }

    public string Name { get; }

    public string Path { get; }

    public string FileName => System.IO.Path.GetFileName(Path);

    public string ReadText() => File.ReadAllText(Path);

    /// <summary>
    /// Reads a folder of NNN.Name.sql files in number order, refusing to return
    /// anything if the set is malformed. A duplicated number means two scripts
    /// have no defined order between them, which for schema changes is a
    /// failure worth stopping on rather than a detail to resolve by guessing.
    /// </summary>
    public static IReadOnlyList<SqlScript> ReadFolder(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            throw new DirectoryNotFoundException($"Script folder not found: {folderPath}");
        }

        var scripts = new List<SqlScript>();
        var problems = new List<string>();

        foreach (var path in Directory.EnumerateFiles(folderPath, "*.sql"))
        {
            var fileName = System.IO.Path.GetFileName(path);
            var match = FileNamePattern().Match(fileName);

            if (!match.Success)
            {
                problems.Add($"'{fileName}' is not named NNN.Name.sql");
                continue;
            }

            scripts.Add(new SqlScript(
                int.Parse(match.Groups["number"].Value),
                match.Groups["name"].Value,
                path));
        }

        foreach (var duplicate in scripts.GroupBy(script => script.Number).Where(group => group.Count() > 1))
        {
            problems.Add(
                $"number {duplicate.Key:000} is used by more than one script: " +
                string.Join(", ", duplicate.Select(script => script.FileName)));
        }

        if (problems.Count > 0)
        {
            throw new InvalidOperationException(
                $"'{folderPath}' is not a valid script folder:{Environment.NewLine}  " +
                string.Join($"{Environment.NewLine}  ", problems));
        }

        return scripts.OrderBy(script => script.Number).ToList();
    }

    [GeneratedRegex(@"^(?<number>\d{3})\.(?<name>.+)\.sql$", RegexOptions.IgnoreCase)]
    private static partial Regex FileNamePattern();
}
