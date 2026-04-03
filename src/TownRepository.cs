using MySqlConnector;

namespace FakeInfo.Api.Src;

public sealed class TownRepository
{
    private readonly string _connectionString;

    public TownRepository(IConfiguration configuration)
    {
        var host = configuration["DB_HOST"] ?? "localhost";
        var database = configuration["DB_NAME"] ?? "addresses";
        var user = configuration["DB_USER"] ?? "root";
        var password = configuration["DB_PASSWORD"] ?? string.Empty;

        _connectionString = $"Server={host};Database={database};User ID={user};Password={password};Charset=utf8mb4;";
    }

    public async Task<PostalTown> GetRandomTownAsync(Random random, CancellationToken cancellationToken = default)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        const string countSql = "SELECT COUNT(*) FROM postal_code;";
        await using var countCommand = new MySqlCommand(countSql, connection);
        var totalRows = Convert.ToInt32(await countCommand.ExecuteScalarAsync(cancellationToken));

        if (totalRows <= 0)
        {
            throw new InvalidOperationException("No postal code rows found in postal_code table.");
        }

        var randomTown = random.Next(0, totalRows);

        const string townSql = "SELECT cPostalCode AS postal_code, cTownName AS town_name FROM postal_code LIMIT @offset, 1;";
        await using var townCommand = new MySqlCommand(townSql, connection);
        townCommand.Parameters.AddWithValue("@offset", randomTown);

        await using var reader = await townCommand.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("Could not read a random town row.");
        }

        return new PostalTown
        {
            PostalCode = reader.GetString("postal_code"),
            TownName = reader.GetString("town_name")
        };
    }
}
