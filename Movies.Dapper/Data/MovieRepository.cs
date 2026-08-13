using Dapper;
using Microsoft.Data.Sqlite;

namespace Movies.Dapper.Data;

public class MovieRepository(string connectionString) : IMovieRepository
{
    public async Task<(IReadOnlyList<MovieRow> Items, int TotalCount)> ListAsync(int page, int pageSize)
    {
        using var connection = new SqliteConnection(connectionString);

        var totalCount = await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Movies;");
        var items = await connection.QueryAsync<MovieRow>(
            "SELECT Id, Title, ReleaseYear, Genre FROM Movies ORDER BY Id LIMIT @PageSize OFFSET @Offset;",
            new { PageSize = pageSize, Offset = (page - 1) * pageSize });

        return (items.ToList(), totalCount);
    }

    public async Task<(IReadOnlyList<MovieRow> Items, int TotalCount)> SearchAsync(string q, int page, int pageSize)
    {
        using var connection = new SqliteConnection(connectionString);

        var pattern = $"%{q}%";
        var totalCount = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Movies WHERE Title LIKE @Pattern OR Genre LIKE @Pattern;",
            new { Pattern = pattern });

        var items = await connection.QueryAsync<MovieRow>(
            """
            SELECT Id, Title, ReleaseYear, Genre FROM Movies
            WHERE Title LIKE @Pattern OR Genre LIKE @Pattern
            ORDER BY Id
            LIMIT @PageSize OFFSET @Offset;
            """,
            new { Pattern = pattern, PageSize = pageSize, Offset = (page - 1) * pageSize });

        return (items.ToList(), totalCount);
    }

    public async Task<MovieRow?> GetByIdAsync(int id)
    {
        using var connection = new SqliteConnection(connectionString);
        return await connection.QuerySingleOrDefaultAsync<MovieRow>(
            "SELECT Id, Title, ReleaseYear, Genre FROM Movies WHERE Id = @Id;", new { Id = id });
    }

    public async Task<MovieRow> CreateAsync(MovieRow row)
    {
        using var connection = new SqliteConnection(connectionString);
        var id = await connection.ExecuteScalarAsync<long>(
            """
            INSERT INTO Movies (Title, ReleaseYear, Genre) VALUES (@Title, @ReleaseYear, @Genre);
            SELECT last_insert_rowid();
            """,
            row);

        row.Id = (int)id;
        return row;
    }

    public async Task<MovieRow?> UpdateAsync(int id, MovieRow row)
    {
        using var connection = new SqliteConnection(connectionString);
        var rowsAffected = await connection.ExecuteAsync(
            "UPDATE Movies SET Title = @Title, ReleaseYear = @ReleaseYear, Genre = @Genre WHERE Id = @Id;",
            new { row.Title, row.ReleaseYear, row.Genre, Id = id });

        if (rowsAffected == 0)
        {
            return null;
        }

        row.Id = id;
        return row;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqliteConnection(connectionString);
        var rowsAffected = await connection.ExecuteAsync("DELETE FROM Movies WHERE Id = @Id;", new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<int> CountAsync()
    {
        using var connection = new SqliteConnection(connectionString);
        return await connection.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Movies;");
    }

    public async Task AddRangeAsync(IEnumerable<MovieRow> rows)
    {
        using var connection = new SqliteConnection(connectionString);
        await connection.ExecuteAsync(
            "INSERT INTO Movies (Title, ReleaseYear, Genre) VALUES (@Title, @ReleaseYear, @Genre);",
            rows);
    }
}
