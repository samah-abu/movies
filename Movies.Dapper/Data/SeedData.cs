namespace Movies.Dapper.Data;

public static class SeedData
{
    private static readonly MovieRow[] Movies =
    [
        new() { Title = "The Shawshank Redemption", ReleaseYear = 1994, Genre = "Drama" },
        new() { Title = "The Godfather", ReleaseYear = 1972, Genre = "Crime" },
        new() { Title = "The Dark Knight", ReleaseYear = 2008, Genre = "Action" },
        new() { Title = "Pulp Fiction", ReleaseYear = 1994, Genre = "Crime" },
        new() { Title = "Forrest Gump", ReleaseYear = 1994, Genre = "Drama" },
        new() { Title = "Inception", ReleaseYear = 2010, Genre = "Sci-Fi" },
        new() { Title = "The Matrix", ReleaseYear = 1999, Genre = "Sci-Fi" },
        new() { Title = "Goodfellas", ReleaseYear = 1990, Genre = "Crime" },
        new() { Title = "Interstellar", ReleaseYear = 2014, Genre = "Sci-Fi" },
        new() { Title = "The Lord of the Rings: The Fellowship of the Ring", ReleaseYear = 2001, Genre = "Fantasy" },
        new() { Title = "Se7en", ReleaseYear = 1995, Genre = "Thriller" },
        new() { Title = "Parasite", ReleaseYear = 2019, Genre = "Thriller" },
    ];

    public static async Task EnsureSeededAsync(IMovieRepository repository)
    {
        if (await repository.CountAsync() > 0)
        {
            return;
        }

        await repository.AddRangeAsync(Movies);
    }
}
