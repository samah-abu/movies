using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Movies.Contracts;
using Movies.EfCore.Data;

namespace Movies.EfCore;

public static class MovieEndpoints
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 100;

    public static RouteGroupBuilder MapMovieEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("", ListAsync);
        group.MapGet("/search", SearchAsync);
        group.MapGet("/{id:int}", GetByIdAsync);
        group.MapPost("", CreateAsync);
        group.MapPut("/{id:int}", UpdateAsync);
        group.MapDelete("/{id:int}", DeleteAsync);

        return group;
    }

    private static async Task<Ok<PagedResult<Movie>>> ListAsync(
        MoviesDbContext db, int page = 1, int pageSize = DefaultPageSize)
    {
        (page, pageSize) = Normalize(page, pageSize);

        var query = db.Movies.OrderBy(m => m.Id);
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => m.ToDto())
            .ToListAsync();

        return TypedResults.Ok(new PagedResult<Movie>(items, page, pageSize, totalCount));
    }

    private static async Task<Ok<PagedResult<Movie>>> SearchAsync(
        MoviesDbContext db, string q, int page = 1, int pageSize = DefaultPageSize)
    {
        (page, pageSize) = Normalize(page, pageSize);

        var pattern = $"%{q}%";
        var query = db.Movies
            .Where(m => EF.Functions.Like(m.Title, pattern) || EF.Functions.Like(m.Genre, pattern))
            .OrderBy(m => m.Id);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => m.ToDto())
            .ToListAsync();

        return TypedResults.Ok(new PagedResult<Movie>(items, page, pageSize, totalCount));
    }

    private static async Task<Results<Ok<Movie>, NotFound>> GetByIdAsync(MoviesDbContext db, int id)
    {
        var entity = await db.Movies.FindAsync(id);
        return entity is null ? TypedResults.NotFound() : TypedResults.Ok(entity.ToDto());
    }

    private static async Task<Created<Movie>> CreateAsync(MoviesDbContext db, CreateMovieRequest request)
    {
        var entity = request.ToEntity();
        db.Movies.Add(entity);
        await db.SaveChangesAsync();

        var dto = entity.ToDto();
        return TypedResults.Created($"/movies/{dto.Id}", dto);
    }

    private static async Task<Results<Ok<Movie>, NotFound>> UpdateAsync(
        MoviesDbContext db, int id, CreateMovieRequest request)
    {
        var entity = await db.Movies.FindAsync(id);
        if (entity is null)
        {
            return TypedResults.NotFound();
        }

        entity.Title = request.Title;
        entity.ReleaseYear = request.ReleaseYear;
        entity.Genre = request.Genre;
        await db.SaveChangesAsync();

        return TypedResults.Ok(entity.ToDto());
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(MoviesDbContext db, int id)
    {
        var entity = await db.Movies.FindAsync(id);
        if (entity is null)
        {
            return TypedResults.NotFound();
        }

        db.Movies.Remove(entity);
        await db.SaveChangesAsync();

        return TypedResults.NoContent();
    }

    private static (int Page, int PageSize) Normalize(int page, int pageSize) =>
        (Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize));
}
