using Microsoft.Data.SqlClient;

namespace DiagnostikaMStore.Data;

internal static class DatabaseInitializer
{
    private const string DatabaseName = "diagnostika_m_store";

    public static void Initialize()
    {
        var scriptPath = ResolveSchemaPath();
        var scriptText = File.ReadAllText(scriptPath);
        ExecuteScript(scriptText);
    }

    private static void ExecuteScript(string scriptText)
    {
        var builder = new SqlConnectionStringBuilder(Database.ConnectionString)
        {
            InitialCatalog = "master"
        };

        using var connection = new SqlConnection(builder.ConnectionString);
        connection.Open();

        foreach (var batch in SplitSqlServerBatches(scriptText))
        {
            if (string.IsNullOrWhiteSpace(batch))
            {
                continue;
            }

            using var command = connection.CreateCommand();
            command.CommandText = batch;
            command.ExecuteNonQuery();
        }
    }

    private static IEnumerable<string> SplitSqlServerBatches(string scriptText)
    {
        var lines = scriptText.Replace("\r\n", "\n").Split('\n');
        var batch = new List<string>();

        foreach (var line in lines)
        {
            if (string.Equals(line.Trim(), "GO", StringComparison.OrdinalIgnoreCase))
            {
                yield return string.Join(Environment.NewLine, batch);
                batch.Clear();
                continue;
            }

            batch.Add(line);
        }

        if (batch.Count > 0)
        {
            yield return string.Join(Environment.NewLine, batch);
        }
    }

    private static string ResolveSchemaPath()
    {
        const string fileName = "setup.sql";
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "database", fileName),
            Path.Combine(Environment.CurrentDirectory, "database", fileName),
            Path.Combine(AppContext.BaseDirectory, fileName)
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        throw new FileNotFoundException(
            $"Не найден SQL-скрипт создания базы данных {DatabaseName}.",
            $"database/{fileName}");
    }
}
