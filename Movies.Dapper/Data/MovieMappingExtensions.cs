using Movies.Contracts;

namespace Movies.Dapper.Data;

public static class MovieMappingExtensions
{
    public static Movie ToDto(this MovieRow row) =>
        new(row.Id, row.Title, row.ReleaseYear, row.Genre);

    public static MovieRow ToRow(this CreateMovieRequest request) =>
        new() { Title = request.Title, ReleaseYear = request.ReleaseYear, Genre = request.Genre };
}
