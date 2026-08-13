using Movies.Contracts;

namespace Movies.EfCore.Data;

public static class MovieMappingExtensions
{
    public static Movie ToDto(this MovieEntity entity) =>
        new(entity.Id, entity.Title, entity.ReleaseYear, entity.Genre);

    public static MovieEntity ToEntity(this CreateMovieRequest request) =>
        new() { Title = request.Title, ReleaseYear = request.ReleaseYear, Genre = request.Genre };
}
