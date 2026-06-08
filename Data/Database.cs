using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace DiagnostikaMStore.Data;

internal static class Database
{
    private const string DefaultConnectionString =
        "Data Source=.\\SQLEXPRESS;Initial Catalog=diagnostika_m_store;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;";

    public static string ConnectionString
    {
        get
        {
            var connectionFile = Path.Combine(AppContext.BaseDirectory, "connection.txt");
            if (File.Exists(connectionFile))
            {
                var fromFile = File.ReadAllText(connectionFile).Trim();
                if (!string.IsNullOrWhiteSpace(fromFile))
                {
                    return fromFile;
                }
            }

            var currentDirectoryConnectionFile = Path.Combine(Environment.CurrentDirectory, "connection.txt");
            if (File.Exists(currentDirectoryConnectionFile))
            {
                var fromFile = File.ReadAllText(currentDirectoryConnectionFile).Trim();
                if (!string.IsNullOrWhiteSpace(fromFile))
                {
                    return fromFile;
                }
            }

            return DefaultConnectionString;
        }
    }

    public static DbConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    public static void AddParameter(this DbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }

    public static int ExecuteInsertAndGetId(DbCommand command, string insertSql)
    {
        command.CommandText = insertSql + Environment.NewLine + "SELECT CAST(SCOPE_IDENTITY() AS int);";
        return Convert.ToInt32(command.ExecuteScalar());
    }
}
