using GameStore.Api.Dtos.Game;
using GameStore.Api.Entity.Game;

namespace GameStore.Api.Endpoints.Game;

public static class GameEndpoints
{
    private const string GameBaseEndpoint = "/api/v1/games";
    private static readonly List<GameDto> games = new()
    {
        new GameDto(1, "The Witcher 3", "RPG", 29.99m, new DateOnly(2015, 5, 19)),
        new GameDto(2, "God of War", "Action", 39.99m, new DateOnly(2018, 4, 20)),
        new GameDto(3, "Stardew Valley", "Simulation", 14.99m, new DateOnly(2016, 2, 26)),
        new GameDto(4, "Elden Ring", "RPG", 59.99m, new DateOnly(2022, 2, 25)),
        new GameDto(5, "Hades", "Roguelike", 24.99m, new DateOnly(2020, 9, 17)),
        new GameDto(6, "Civilization VI", "Strategy", 59.99m, new DateOnly(2016, 10, 21))
    };

    public static void MapGameEndpoints(this WebApplication app)
    {
        RouteGroupBuilder gameGroup = app.MapGroup(prefix: GameBaseEndpoint);
        
        gameGroup.MapGet("/", () => games);

        gameGroup.MapGet("/{id:int}", (int id) => games.FirstOrDefault((GameDto g) => g.Id == id))
            .WithName("GetGames");

        gameGroup.MapPost("/", (CreateGameDto createGameDto) =>
        {
            GameDto g = new GameDto(
                games.Count() + 1,
                createGameDto.Name,
                createGameDto.Genre,
                createGameDto.Price,
                createGameDto.ReleaseDate
            );
            games.Add(g);
            return Results.CreatedAtRoute("GetGames", new { id = g.Id }, createGameDto);
        });
        
        gameGroup.MapPut("/{id:int}", (UpdateGameDto updateGameDto, int id) =>
        {
            int index = games.FindIndex((GameDto g) => g.Id == updateGameDto.Id);
            if (index == -1)
            {
                return Results.NotFound();
            }
            
            games[index] = new GameDto(
                updateGameDto.Id,
                updateGameDto.Name,
                updateGameDto.Genre,
                updateGameDto.Price,
                updateGameDto.ReleaseDate
            );
            return Results.NoContent();
        });
        
        gameGroup.MapDelete("/{id}", (int id) =>
        {
            games.RemoveAll((GameDto g) => g.Id == id);
            return Results.NoContent();
        });
    }

}