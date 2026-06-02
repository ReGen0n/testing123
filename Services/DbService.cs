
using Kolokwium.DTOs;
using Microsoft.Data.SqlClient;

namespace Kolokwium.Services;

public class DbService : IDbService
{
    private readonly string _connectionString;

    public DbService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<MakerDto?> GetMakerAsync(int id)
    {
        var query = "SELECT Id, Name FROM Makers WHERE Id = @Id";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync()) return null;

        return new MakerDto
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1)
        };
    }

    public async Task CreateMakerAsync(CreateMakerDto dto)
    {
        var query = "INSERT INTO Makers (Name) VALUES (@Name)";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Name", dto.Name);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> UpdateMakerAsync(int id, UpdateMakerDto dto)
    {
        var query = "UPDATE Makers SET Name=@Name WHERE Id=@Id";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@Name", dto.Name);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> DeleteMakerAsync(int id)
    {
        var query = "DELETE FROM Makers WHERE Id=@Id";

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", id);

        var rows = await command.ExecuteNonQueryAsync();
        return rows > 0;
    }
}
