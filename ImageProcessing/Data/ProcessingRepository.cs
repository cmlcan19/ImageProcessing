using Dapper;
using ImageProcessing.Models;

namespace ImageProcessing.Data;

public class ProcessingRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ProcessingRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<int> InsertRunAsync(ProcessingRun run)
    {
        using var connection = _connectionFactory.CreateConnection();

        string sql = """
        INSERT INTO ProcessingRuns
        (
            OperationName,
            ImageCount,
            DurationMs,
            AllocatedMemoryMb,
            WorkingSetMemoryMb,
            IsOptimized
        )
        VALUES
        (
            @OperationName,
            @ImageCount,
            @DurationMs,
            @AllocatedMemoryMb,
            @WorkingSetMemoryMb,
            @IsOptimized
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT);
        """;

        return await connection.ExecuteScalarAsync<int>(sql, run);
    }

    public async Task<List<ProcessingRun>> GetLastRunsAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        string sql = """
        SELECT TOP 20
            Id,
            OperationName,
            ImageCount,
            DurationMs,
            AllocatedMemoryMb,
            WorkingSetMemoryMb,
            IsOptimized
        FROM ProcessingRuns
        ORDER BY Id DESC;
        """;

        var result = await connection.QueryAsync<ProcessingRun>(sql);

        return result.ToList();
    }
}