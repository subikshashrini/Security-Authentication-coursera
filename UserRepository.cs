using System.Data;
using Microsoft.Data.SqlClient;

namespace SafeVault.Data;

public record UserRecord(int UserId, string Username, string Email);

public interface IUserRepository
{
    Task<int> InsertAsync(string username, string email, CancellationToken ct = default);
    Task<UserRecord?> GetByUsernameAsync(string username, CancellationToken ct = default);
}

public sealed class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _factory;
    public UserRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<int> InsertAsync(string username, string email, CancellationToken ct = default)
    {
        using var conn = await _factory.CreateOpenConnectionAsync(ct);
        const string sql = @"INSERT INTO Users (Username, Email) VALUES (@u, @e); SELECT CAST(SCOPE_IDENTITY() as int);";
        await using var cmd = new SqlCommand(sql, (SqlConnection)conn);
        cmd.Parameters.Add(new SqlParameter("@u", SqlDbType.NVarChar, 100) { Value = username });
        cmd.Parameters.Add(new SqlParameter("@e", SqlDbType.NVarChar, 100) { Value = email });
        var idObj = await cmd.ExecuteScalarAsync(ct);
        return idObj is int id ? id : 0;
    }

    public async Task<UserRecord?> GetByUsernameAsync(string username, CancellationToken ct = default)
    {
        using var conn = await _factory.CreateOpenConnectionAsync(ct);
        const string sql = @"SELECT TOP 1 UserID, Username, Email FROM Users WHERE Username = @u";
        await using var cmd = new SqlCommand(sql, (SqlConnection)conn);
        cmd.Parameters.Add(new SqlParameter("@u", SqlDbType.NVarChar, 100) { Value = username });
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return new UserRecord(reader.GetInt32(0), reader.GetString(1), reader.GetString(2));
        }
        return null;
    }
}
