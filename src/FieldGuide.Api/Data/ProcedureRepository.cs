using System.Text.Json;
using FieldGuide.Core.Domain;
using Microsoft.Data.Sqlite;

namespace FieldGuide.Api.Data;

/// <summary>
/// Reads and writes procedures.
/// </summary>
public sealed class ProcedureRepository : IProcedureRepository
{
    private const string SelectColumns = "SELECT id, name, version, steps_json FROM procedures";

    private readonly string _connectionString;

    public ProcedureRepository(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<Procedure> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " WHERE id = $id";
        command.Parameters.AddWithValue("$id", id.ToString());

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    public async Task<IReadOnlyList<Procedure>> ListAsync(CancellationToken cancellationToken)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = SelectColumns + " ORDER BY name";

        var procedures = new List<Procedure>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            procedures.Add(Map(reader));
        }
        return procedures;
    }

    public async Task AddAsync(Procedure procedure, CancellationToken cancellationToken)
    {
        await using var connection = await OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO procedures (id, name, version, steps_json) VALUES ($id, $name, $version, $steps)";
        command.Parameters.AddWithValue("$id", procedure.Id.ToString());
        command.Parameters.AddWithValue("$name", procedure.Name);
        command.Parameters.AddWithValue("$version", procedure.Version);
        command.Parameters.AddWithValue("$steps", JsonSerializer.Serialize(procedure.Steps));
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<SqliteConnection> OpenAsync(CancellationToken cancellationToken)
    {
        var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private static Procedure Map(SqliteDataReader reader) => new(
        Guid.Parse(reader.GetString(0)),
        reader.GetString(1),
        reader.GetInt32(2),
        JsonSerializer.Deserialize<List<Step>>(reader.GetString(3)));
}
