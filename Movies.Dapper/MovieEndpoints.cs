using Microsoft.AspNetCore.Http.HttpResults;
using Movies.Contracts;
using Movies.Dapper.Data;

namespace Movies.Dapper;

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
        IMovieRepository repository, int page = 1, int pageSize = DefaultPageSize)
    {
        (page, pageSize) = Normalize(page, pageSize);

        var (rows, totalCount) = await repository.ListAsync(page, pageSize);
        var items = rows.Select(r => r.ToDto()).ToList();

        return TypedResults.Ok(new PagedResult<Movie>(items, page, pageSize, totalCount));
    }

    private static async Task<Ok<PagedResult<Movie>>> SearchAsync(
        IMovieRepository repository, string q, int page = 1, int pageSize = DefaultPageSize)
    {
        (page, pageSize) = Normalize(page, pageSize);

        var (rows, totalCount) = await repository.SearchAsync(q, page, pageSize);
        var items = rows.Select(r => r.ToDto()).ToList();

        return TypedResults.Ok(new PagedResult<Movie>(items, page, pageSize, totalCount));
    }

    private static async Task<Results<Ok<Movie>, NotFound>> GetByIdAsync(IMovieRepository repository, int id)
    {
        var row = await repository.GetByIdAsync(id);
        return row is null ? TypedResults.NotFound() : TypedResults.Ok(row.ToDto());
    }

    private static async Task<Created<Movie>> CreateAsync(IMovieRepository repository, CreateMovieRequest request)
    {
        var created = await repository.CreateAsync(request.ToRow());
        var dto = created.ToDto();
        return TypedResults.Created($"/movies/{dto.Id}", dto);
    }

    private static async Task<Results<Ok<Movie>, NotFound>> UpdateAsync(
        IMovieRepository repository, int id, CreateMovieRequest request)
    {
        var updated = await repository.UpdateAsync(id, request.ToRow());
        return updated is null ? TypedResults.NotFound() : TypedResults.Ok(updated.ToDto());
    }

    private static async Task<Results<NoContent, NotFound>> DeleteAsync(IMovieRepository repository, int id)
    {
        var deleted = await repository.DeleteAsync(id);
        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    private static (int Page, int PageSize) Normalize(int page, int pageSize) =>
        (Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize));
}
