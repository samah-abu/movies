using System.Net;
using System.Net.Http.Json;
using Movies.Contracts;

namespace Movies.Dapper.Tests;

public class MovieEndpointsTests : IClassFixture<MovieApiFactory>
{
    private readonly HttpClient _client;

    public MovieEndpointsTests(MovieApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetMovies_ReturnsSeededMovies_WithDefaultPaging()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<Movie>>("/movies");

        Assert.NotNull(result);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.True(result.TotalCount >= 12);
        Assert.Equal(10, result.Items.Count);
    }

    [Fact]
    public async Task GetMovies_RespectsCustomPageAndPageSize()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<Movie>>("/movies?page=2&pageSize=5");

        Assert.NotNull(result);
        Assert.Equal(2, result.Page);
        Assert.Equal(5, result.PageSize);
        Assert.Equal(5, result.Items.Count);
    }

    [Fact]
    public async Task SearchMovies_MatchesTitle()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<Movie>>("/movies/search?q=matrix");

        Assert.NotNull(result);
        Assert.Contains(result.Items, m => m.Title == "The Matrix");
    }

    [Fact]
    public async Task SearchMovies_MatchesGenre_CaseInsensitive()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<Movie>>("/movies/search?q=SCI-FI");

        Assert.NotNull(result);
        Assert.True(result.TotalCount >= 3);
        Assert.All(result.Items, m => Assert.Equal("Sci-Fi", m.Genre));
    }

    [Fact]
    public async Task GetMovieById_ReturnsMovie_WhenFound()
    {
        var list = await _client.GetFromJsonAsync<PagedResult<Movie>>("/movies");
        var existingId = list!.Items[0].Id;

        var movie = await _client.GetFromJsonAsync<Movie>($"/movies/{existingId}");

        Assert.NotNull(movie);
        Assert.Equal(existingId, movie.Id);
    }

    [Fact]
    public async Task GetMovieById_ReturnsNotFound_WhenMissing()
    {
        var response = await _client.GetAsync("/movies/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateMovie_ReturnsCreated_WithLocationHeader()
    {
        var request = new CreateMovieRequest($"Test Movie {Guid.NewGuid():N}", 2020, "Comedy");

        var response = await _client.PostAsJsonAsync("/movies", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<Movie>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal(request.Title, created.Title);
    }

    [Fact]
    public async Task CreateMovie_ReturnsValidationProblem_WhenInvalid()
    {
        var request = new CreateMovieRequest("", 1700, "");

        var response = await _client.PostAsJsonAsync("/movies", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateMovie_ReturnsUpdatedMovie_WhenFound()
    {
        var createRequest = new CreateMovieRequest($"Update Target {Guid.NewGuid():N}", 2000, "Drama");
        var createResponse = await _client.PostAsJsonAsync("/movies", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<Movie>();

        var updateRequest = new CreateMovieRequest($"Updated Title {Guid.NewGuid():N}", 2001, "Action");
        var updateResponse = await _client.PutAsJsonAsync($"/movies/{created!.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<Movie>();
        Assert.Equal(updateRequest.Title, updated!.Title);
        Assert.Equal(updateRequest.ReleaseYear, updated.ReleaseYear);
        Assert.Equal(updateRequest.Genre, updated.Genre);
    }

    [Fact]
    public async Task UpdateMovie_ReturnsNotFound_WhenMissing()
    {
        var updateRequest = new CreateMovieRequest("Doesn't Matter", 2001, "Action");

        var response = await _client.PutAsJsonAsync("/movies/999999", updateRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteMovie_ReturnsNoContent_WhenFound()
    {
        var createRequest = new CreateMovieRequest($"Delete Target {Guid.NewGuid():N}", 2005, "Horror");
        var createResponse = await _client.PostAsJsonAsync("/movies", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<Movie>();

        var deleteResponse = await _client.DeleteAsync($"/movies/{created!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/movies/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteMovie_ReturnsNotFound_WhenMissing()
    {
        var response = await _client.DeleteAsync("/movies/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
