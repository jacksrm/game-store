# GameStore API

A REST API for a game and genre catalog, built with ASP.NET Core Minimal API. Data is persisted in SQLite through Entity Framework Core.

## Technologies

- .NET 10
- ASP.NET Core Minimal API
- Entity Framework Core 10
- SQLite

## Features

- Game CRUD operations under `/games`;
- genre retrieval, update, and deletion under `/genres`;
- game DTO validation;
- migrations applied automatically on startup;
- seed data for five genres and three games.

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)

## Running the project

From the repository root, restore dependencies and start the API:

```bash
dotnet restore GameStore.Api/GameStore.Api.csproj
dotnet run --project GameStore.Api
```

In development, the API is available at `http://localhost:5141`. An HTTPS profile is also configured at `https://localhost:7054`.

On the first run, or whenever a new migration is available, the SQLite database `GameStore.db` is created or updated automatically inside `GameStore.Api/`. Seed data includes the Fighting, RPG, Platformer, Racing, and Sports genres, as well as three games.

## Endpoints

### Games

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/games` | Lists games with their genre names. |
| `GET` | `/games/{id}` | Gets game details. |
| `POST` | `/games` | Creates a game. |
| `PUT` | `/games/{id}` | Updates a game. |
| `DELETE` | `/games/{id}` | Deletes a game. |

Creation example:

```http
POST http://localhost:5141/games
Content-Type: application/json

{
  "name": "Astro Bot",
  "genreId": 3,
  "price": 59.99,
  "releaseDate": "2024-09-06"
}
```

Game fields are `name`, `genreId`, `price`, and `releaseDate`. The name accepts up to 50 characters, and the price must be between `0` and `1000`.

### Genres

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/genres` | Lists genres. |
| `GET` | `/genres/{id}` | Gets a genre. |
| `POST` | `/genres` | Creates a genre. |
| `PUT` | `/genres/{id}` | Updates a genre. |
| `DELETE` | `/genres/{id}` | Deletes a genre and, by cascade, its games. |

Payload for creating or updating a genre:

```json
{
  "name": "Adventure"
}
```

> Note: the `POST /genres` route is mapped, but the current implementation does not add the entity to the context before saving. Therefore, it does not yet persist new genres; the code must be fixed for the endpoint to work as described.

## Project structure

```text
GameStore.Api/
├── Data/          # Context, migrations, configuration, and seed data
├── Dtos/          # API input and output contracts
├── Endpoints/     # Minimal API route mappings
├── Models/        # Game and Genre entities
├── Properties/    # Local launch profiles
└── Program.cs     # Application configuration and startup
```

## Manual testing

The `GameStore.Api/Endpoints/games.http` file contains ready-to-run requests for testing game CRUD operations with clients that support `.http` files, such as Visual Studio Code with the REST Client extension or Visual Studio.

## Database and migrations

Migrations are applied by the `MigrateDb()` method during startup. To create a new migration, run:

```bash
dotnet ef migrations add NomeDaMigracao --project GameStore.Api
```

Because the application applies migrations on startup, running `dotnet ef database update` is not necessary during the normal development workflow.
