using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {

        var connString = builder.Configuration.GetConnectionString("GameStore");

        builder.Services.AddSqlite<GameStoreContext>(
            connString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre { Name = "Fighting" },
                        new Genre { Name = "RPG" },
                        new Genre { Name = "Platformer" },
                        new Genre { Name = "Racing" },
                        new Genre { Name = "Sports" }
                    );

                    context.SaveChanges();
                }

                if (!context.Set<Game>().Any())
                {
                    context.Set<Game>().AddRange(
                        new Game { Name = "Street Fighter II", GenreId = 1, Price = 19.99M, ReleaseDate = new DateOnly(1992, 7, 15) },
                        new Game { Name = "Final Fantasy VII Rebirth", GenreId = 2, Price = 69.99M, ReleaseDate = new DateOnly(2024, 2, 29) },
                        new Game { Name = "Astro Bot", GenreId = 3, Price = 59.99M, ReleaseDate = new DateOnly(2024, 9, 6) }
                    );

                    context.SaveChanges();
                }
            })
        );

    }
}