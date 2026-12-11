using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Identity;

namespace SecureNotes
{
    public static class Database
    {
        public static SqliteConnection Open()
        {
            SqliteConnection connection = new SqliteConnection("Data Source=notes.db;Foreign Keys=True");
            connection.Open();
            return connection;
        }
        //------------------------------------------------------------------------
        public static void Initialize()
        {
            using (SqliteConnection connection = Open())
            {
                using (SqliteCommand command = connection.CreateCommand())
                {
                    //Create tables
                    command.CommandText = "CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY, Username TEXT UNIQUE NOT NULL, PasswordHash TEXT NOT NULL)";
                    command.ExecuteNonQuery();
                    command.CommandText = "CREATE TABLE IF NOT EXISTS Notes (Id INTEGER PRIMARY KEY, UserId INTEGER NOT NULL, Body TEXT NOT NULL CHECK(length(Body) BETWEEN 1 AND 250), FOREIGN KEY(UserId) REFERENCES Users(Id))";
                    command.ExecuteNonQuery();
                }
                AddDemoUser(connection, "student", "DemoPass123!");
                AddDemoUser(connection, "tester", "TestPass123!");
            }
        }
        //------------------------------------------------------------------------
        static void AddDemoUser(SqliteConnection connection, string strUsername, string strPassword)
        {
            //Password hashing
            PasswordHasher<string> hasher = new PasswordHasher<string>();
            string strHash = hasher.HashPassword(strUsername, strPassword);

            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = "INSERT OR IGNORE INTO Users (Username, PasswordHash) VALUES ($name, $hash)";
                command.Parameters.AddWithValue("$name", strUsername);
                command.Parameters.AddWithValue("$hash", strHash);
                command.ExecuteNonQuery();
            }
        }
    }
}
