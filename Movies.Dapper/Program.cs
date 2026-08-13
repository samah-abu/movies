using Movies.Dapper;
using Movies.Dapper.Data;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("MoviesDb")!;

builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddSingleton<IMovieRepository>(_ => new MovieRepository(connectionString));

var app = builder.Build();

DatabaseMigrator.EnsureMigrated(connectionString);
await SeedData.EnsureSeededAsync(app.Services.GetRequiredService<IMovieRepository>());

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGroup("/movies").MapMovieEndpoints();

app.Run();

public partial class Program { }
