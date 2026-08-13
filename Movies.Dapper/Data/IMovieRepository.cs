namespace Movies.Dapper.Data;

public interface  IMovieRepository
{
    Task<(IReadOnlyList<MovieRow> Items, int TotalCount)> ListAsync(int page, int pageSize);

    Task<(IReadOnlyList<MovieRow> Items, int TotalCount)> SearchAsync(string q, int page, int pageSize);

    Task<MovieRow?> GetByIdAsync(int id);

    Task<MovieRow> CreateAsync(MovieRow row);

    Task<MovieRow?> UpdateAsync(int id, MovieRow row);

    Task<bool> DeleteAsync(int id);

    Task<int> CountAsync();

    Task AddRangeAsync(IEnumerable<MovieRow> rows);
}
