using System.Data;
using Microsoft.Data.SqlClient;
using TrialFlow.Application.Subjects;
using TrialFlow.Domain.Subjects;

namespace TrialFlow.Infrastructure.Subjects;

public sealed class SqlSubjectRepository(string connectionString) : ISubjectRepository
{
    public async Task<Subject?> GetByIdAsync(Guid subjectId)
    {
        const string query = """
            SELECT SubjectId, SubjectNumber, TransactionTimeInUTC
            FROM dbo.Subjects
            WHERE SubjectId = @SubjectId;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@SubjectId", SqlDbType.UniqueIdentifier).Value = subjectId;

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadSubject(reader) : null;
    }

    public async Task<Subject?> GetBySubjectNumberAsync(string subjectNumber)
    {
        const string query = """
            SELECT SubjectId, SubjectNumber, TransactionTimeInUTC
            FROM dbo.Subjects
            WHERE SubjectNumber = @SubjectNumber;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@SubjectNumber", SqlDbType.NVarChar, 128).Value = subjectNumber;

        await using var reader = await command.ExecuteReaderAsync();
        return await reader.ReadAsync() ? ReadSubject(reader) : null;
    }

    public async Task AddAsync(Subject subject)
    {
        const string existingSubjectQuery = """
            SELECT SubjectNumber
            FROM dbo.Subjects WITH (UPDLOCK, HOLDLOCK)
            WHERE SubjectId = @SubjectId;
            """;
        const string insertSubjectQuery = """
            INSERT INTO dbo.Subjects (SubjectId, SubjectNumber, TransactionTimeInUTC)
            VALUES (@SubjectId, @SubjectNumber, @TransactionTimeInUTC);
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable);

        await using (var checkCommand = new SqlCommand(existingSubjectQuery, connection, transaction))
        {
            checkCommand.Parameters.Add("@SubjectId", SqlDbType.UniqueIdentifier).Value = subject.SubjectId;

            var existingSubjectNumber = await checkCommand.ExecuteScalarAsync() as string;
            if (existingSubjectNumber is not null)
            {
                if (existingSubjectNumber != subject.SubjectNumber)
                {
                    throw new InvalidOperationException(
                        $"Subject ID '{subject.SubjectId}' already exists with a different subject number.");
                }

                await transaction.CommitAsync();
                return;
            }
        }

        await using (var insertCommand = new SqlCommand(insertSubjectQuery, connection, transaction))
        {
            AddSubjectParameters(insertCommand, subject);
            await insertCommand.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
    }

    public async Task UpdateAsync(Subject subject)
    {
        const string query = """
            UPDATE dbo.Subjects
            SET SubjectNumber = @SubjectNumber,
                TransactionTimeInUTC = @TransactionTimeInUTC
            WHERE SubjectId = @SubjectId;
            """;

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        AddSubjectParameters(command, subject);

        if (await command.ExecuteNonQueryAsync() != 1)
        {
            throw new KeyNotFoundException($"Subject '{subject.SubjectId}' was not found.");
        }
    }

    public async Task DeleteAsync(Subject subject)
    {
        const string query = "DELETE FROM dbo.Subjects WHERE SubjectId = @SubjectId;";

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@SubjectId", SqlDbType.UniqueIdentifier).Value = subject.SubjectId;

        if (await command.ExecuteNonQueryAsync() != 1)
        {
            throw new KeyNotFoundException($"Subject '{subject.SubjectId}' was not found.");
        }
    }

    private static Subject ReadSubject(SqlDataReader reader)
    {
        return new Subject(reader.GetString(1))
        {
            SubjectId = reader.GetGuid(0),
            TransactionTimeInUTC = reader.GetDateTime(2)
        };
    }

    private static void AddSubjectParameters(SqlCommand command, Subject subject)
    {
        command.Parameters.Add("@SubjectId", SqlDbType.UniqueIdentifier).Value = subject.SubjectId;
        command.Parameters.Add("@SubjectNumber", SqlDbType.NVarChar, 128).Value = subject.SubjectNumber;
        command.Parameters.Add("@TransactionTimeInUTC", SqlDbType.DateTime2).Value = subject.TransactionTimeInUTC;
    }
}
