using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;

public static class GenreEndpoints
{
    const string GetGenreEndpoint = "GetGenre";

    public static void MapGenreEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        group.MapGet("/", async (GameStoreContext db) =>
        {
            return await db
                .Genres
                .Select(genre => new GenreDto(genre.Id, genre.Name))
                .AsNoTracking()
                .ToListAsync();
        });

        group.MapGet("/{id}", async (int id, GameStoreContext db) =>
        {
            var genre = await db.Genres.FindAsync(id);

            if (genre is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(new GenreDto(genre.Id, genre.Name));
        }).WithName(GetGenreEndpoint);

        group.MapPost("/", async (CreateGenreDto createGenre, GameStoreContext db) =>
        {
            Genre genre = new() { Name = createGenre.Name };

            await db.SaveChangesAsync();

            return Results.CreatedAtRoute(
                GetGenreEndpoint,
                new { id = genre.Id },
                new GenreDto(genre.Id, genre.Name)
            );
        });

        group.MapPut("/{id}", async (int id, UpdateGenreDto updateGenre, GameStoreContext db) =>
        {
            var genre = await db.Genres.FindAsync(id);

            if (genre is null)
            {
                return Results.NotFound();
            }

            genre.Name = updateGenre.Name;

            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        group.MapDelete("/{id}", async (int id, GameStoreContext db) =>
        {
            await db
                .Genres
                .Where(genre => genre.Id == id)
                .ExecuteDeleteAsync();

            return Results.NoContent();
        });
    }
}