using GameStore.Data;
using GameStore.Dtos;
using GameStore.Entities;
using GameStore.Mapping;
using Microsoft.EntityFrameworkCore;
namespace GameStore.Endpoints;

public static class GameEndpoints
{

    public static RouteGroupBuilder MapGameEndpoints(this WebApplication app)
    {
        const string GetGamesEndpoint = "GetName";

        var group = app.MapGroup("games").WithParameterValidation();

        group.MapGet("/", async (GameStoreContext dbContext) =>
           await dbContext.Games
                .Include(game => game.Genre)
                .Select(game => game.ToDto())
                .AsNoTracking()
                .ToListAsync()
         );

        group.MapGet("/{id}",async (int id, GameStoreContext dbContext) =>
        {
            Game? game = await dbContext.Games.FindAsync(id);
            return game is not null ? Results.Ok(game.ToGameDetailsDto) : Results.NotFound();

        })
        .WithName(GetGamesEndpoint);

        group.MapPost("/",async (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            // Mapping dto to entity
            Game game = newGame.ToEntity();
            dbContext.Games.Add(game);
            await dbContext.SaveChangesAsync();
            // Mapping entity to dto
            return Results.CreatedAtRoute(GetGamesEndpoint, new { id = game.Id }, game.ToGameDetailsDto());
        });

        group.MapPut("/{id}", async(int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
        {
            var existingGame = await dbContext.Games.FindAsync(id);
            if (existingGame is null)
            {
                return Results.NotFound();
            }

            dbContext.Entry(existingGame).CurrentValues.SetValues(updatedGame.ToEntity(id));
            await dbContext.SaveChangesAsync();
            return Results.NoContent();
        });

        group.MapDelete("/{id}", async(int id, GameStoreContext dbContext) =>
        {
            await dbContext.Games
                .Where(game => game.Id == id)
                .ExecuteDeleteAsync();
            return Results.NoContent();
        });

        return group;
    }

}