using Dapper;
using Microsoft.Data.SqlClient;

namespace messages;

public static class Database {
    public static string ConnectionString = "";

    public static async Task<IEnumerable<User>> GetUsers() {
        await using var connection = new SqlConnection(ConnectionString);

        return await connection.QueryAsync<User>(
            "SELECT * FROM Users");
    }

    public static async Task<bool> UserExists(string? googleId) {
        await using var connection = new SqlConnection(ConnectionString);

        var userCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM Users WHERE GoogleId = @googleId",
            new { googleId });

        if (userCount == 0) return false;
        return true;
    }

    public static async Task AddUserIfNew(string? googleId, string? email, string? name) {
        await using var connection = new SqlConnection(ConnectionString);

        await connection.ExecuteAsync(
            @"IF NOT EXISTS (SELECT 1 FROM Users WHERE GoogleId = @googleId)
                INSERT INTO Users (GoogleId, Email, Name) VALUES (@googleId, @email, @name)",
            new { googleId, email, name });
    }
}
