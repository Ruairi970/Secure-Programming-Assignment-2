using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Identity;

public static class Database
{
    public static SqliteConnection Open()
    {
        var connection = new SqliteConnection("Data Source=notes.db;Foreign Keys=True");
        connection.Open();
        return connection;
    }

    public static void Initialize()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY, Username TEXT UNIQUE NOT NULL,
                PasswordHash TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Notes (
                Id INTEGER PRIMARY KEY, UserId INTEGER NOT NULL,
                Body TEXT NOT NULL CHECK(length(Body) BETWEEN 1 AND 250),
                FOREIGN KEY(UserId) REFERENCES Users(Id)
            );
            """;
        command.ExecuteNonQuery();
        AddDemoUser(connection, "student", "DemoPass123!");
        AddDemoUser(connection, "tester", "TestPass123!");
    }

    private static void AddDemoUser(SqliteConnection connection, string username, string password)
    {
        var hasher = new PasswordHasher<string>();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT OR IGNORE INTO Users (Username, PasswordHash) VALUES ($name, $hash)";
        command.Parameters.AddWithValue("$name", username);
        command.Parameters.AddWithValue("$hash", hasher.HashPassword(username, password));
        command.ExecuteNonQuery();
    }
}
