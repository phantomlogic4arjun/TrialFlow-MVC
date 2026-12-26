using Microsoft.Data.SqlClient;

namespace TrialFlow.Infrastructure.Subjects;

public static class SubjectDatabaseInitializer
{
    public static async Task InitializeAsync(string connectionString)
    {
        const string query = """
            IF OBJECT_ID(N'dbo.Subjects', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Subjects
                (
                    SubjectId uniqueidentifier NOT NULL CONSTRAINT PK_Subjects PRIMARY KEY,
                    SubjectNumber nvarchar(128) NOT NULL,
                    TransactionTimeInUTC datetime2(7) NOT NULL
                );
            END;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        await command.ExecuteNonQueryAsync();
    }
}
