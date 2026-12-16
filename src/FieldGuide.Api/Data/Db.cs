using Microsoft.Data.Sqlite;

namespace FieldGuide.Api.Data;

public static class Db
{
    public static string ConnStr = "Data Source=fieldguide.db";

    private static SqliteConnection _conn;

    public static SqliteConnection Conn
    {
        get
        {
            if (_conn == null)
            {
                _conn = new SqliteConnection(ConnStr);
                _conn.Open();
            }
            return _conn;
        }
    }

    public static void Init()
    {
        Exec(@"CREATE TABLE IF NOT EXISTS procedures (
                 id TEXT PRIMARY KEY,
                 name TEXT NOT NULL,
                 version INTEGER NOT NULL,
                 steps_json TEXT NOT NULL)");

        Exec(@"CREATE TABLE IF NOT EXISTS sessions (
                 id TEXT PRIMARY KEY,
                 procedure_id TEXT,
                 tech_name TEXT,
                 tech_email TEXT,
                 status TEXT,
                 started_at TEXT,
                 completed_at TEXT,
                 data TEXT)");

        SeedData.Seed();
    }

    public static int Exec(string sql)
    {
        var cmd = Conn.CreateCommand();
        cmd.CommandText = sql;
        return cmd.ExecuteNonQuery();
    }

    public static List<Dictionary<string, object>> Query(string sql)
    {
        var cmd = Conn.CreateCommand();
        cmd.CommandText = sql;
        var reader = cmd.ExecuteReader();
        var rows = new List<Dictionary<string, object>>();
        while (reader.Read())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            rows.Add(row);
        }
        return rows;
    }
}
