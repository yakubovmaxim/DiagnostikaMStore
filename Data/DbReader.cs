using System.Data.Common;

namespace DiagnostikaMStore.Data;

internal static class DbReader
{
    public static int Int32(DbDataReader reader, string name) => Convert.ToInt32(reader[name]);

    public static decimal Decimal(DbDataReader reader, string name) => Convert.ToDecimal(reader[name]);

    public static DateTime DateTime(DbDataReader reader, string name) => Convert.ToDateTime(reader[name]);

    public static string String(DbDataReader reader, string name)
    {
        var value = reader[name];
        return value == DBNull.Value ? string.Empty : Convert.ToString(value) ?? string.Empty;
    }
}
