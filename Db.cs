using Npgsql;
namespace Clinic;

public class Db(IConfiguration cfg)
{
    private readonly string _cs = cfg.GetConnectionString("Default")
        ?? "Host=localhost;Database=clinic;Username=admin;Password=admin123";

    public async Task<List<Dictionary<string, object?>>> Query(string sql, params (string, object?)[] args)
    {
        await using var con = new NpgsqlConnection(_cs);
        await con.OpenAsync();
        await using var cmd = Make(con, sql, args);
        await using var r = await cmd.ExecuteReaderAsync();
        var list = new List<Dictionary<string, object?>>();
        while (await r.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < r.FieldCount; i++)
                row[r.GetName(i)] = r.IsDBNull(i) ? null : r.GetValue(i);
            list.Add(row);
        }
        return list;
    }

    public async Task Exec(string sql, params (string, object?)[] args)
    {
        await using var con = new NpgsqlConnection(_cs);
        await con.OpenAsync();
        await using var cmd = Make(con, sql, args);
        await cmd.ExecuteNonQueryAsync();
    }

    private static NpgsqlCommand Make(NpgsqlConnection con, string sql, (string, object?)[] args)
    {
        var cmd = new NpgsqlCommand(sql, con);
        foreach (var (k, v) in args) cmd.Parameters.AddWithValue(k, v ?? DBNull.Value);
        return cmd;
    }
}
