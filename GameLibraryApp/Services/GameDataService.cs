using GameLibraryApp.Models;
using SQLite;

namespace GameLibraryApp.Services
{
    public sealed class GameDataService
    {
        private SQLiteAsyncConnection? database;

        private GameDataService()
        {
        }

        public static GameDataService Instance { get; } = new();

        private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
        {
            if (database is not null)
            {
                return database;
            }
    
            if (database is not null)
            {
                return database;
            }
    
            var databasePath = Path.Combine(
                FileSystem.AppDataDirectory,
                "GameLibrary.db3");
    
            var connection = new SQLiteAsyncConnection(
                databasePath,
                SQLiteOpenFlags.ReadWrite |
                SQLiteOpenFlags.Create |
                SQLiteOpenFlags.SharedCache);
    
            await connection.CreateTableAsync<GameItem>();
    
            if (await connection.Table<GameItem>().CountAsync() == 0)
            {
                await connection.InsertAllAsync(CreateInitialGames());
            }
    
            database = connection;
            return connection;
        }

        public async Task<List<GameItem>> GetGamesAsync()
        {
            var connection = await GetDatabaseAsync();

            return await connection
                .Table<GameItem>()
                .OrderBy(game => game.Title)
                .ToListAsync();
        }

        public async Task<GameItem?> GetGameAsync(int id)
        {
            var connection = await GetDatabaseAsync();

            return await connection
                .Table<GameItem>()
                .Where(game => game.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<GameItem>> GetWishlistGamesAsync()
        {
            var connection = await GetDatabaseAsync();

            return await connection
                .Table<GameItem>()
                .Where(game => game.IsInWishlist)
                .OrderBy(game => game.Title)
                .ToListAsync();
        }

        public async Task<int> SaveGameAsync(GameItem game)
        {
            var connection = await GetDatabaseAsync();

            if (game.Id == 0)
            {
                return await connection.InsertAsync(game);
            }

            return await connection.UpdateAsync(game);
        }

        public async Task<int> DeleteGameAsync(GameItem game)
        {
            var connection = await GetDatabaseAsync();
            return await connection.DeleteAsync(game);
        }

        public async Task<int> SetWishlistStatusAsync(
            GameItem game,
            bool isInWishlist)
        {
            game.IsInWishlist = isInWishlist;
            return await SaveGameAsync(game);
        }

        private static List<GameItem> CreateInitialGames()
        {
            return
            [
                new GameItem
                {
                    Title = "Slay The Spire 2",
                    Genre = "Strategy",
                    Platform = "PC",
                    ReleaseYear = 2026,
                    Rating = 3,
                    Description = "The iconic roguelike deckbuilder returns. " +
                    "Craft a unique deck, encounter bizarre creatures, " +
                    "and discover relics of immense power in Slay the Spire 2!",
                    ImageName = "sts2.png",
                    IsInWishlist = true
                },
                new GameItem
                {
                    Title = "R.E.P.O",
                    Genre = "Action",
                    Platform = "PC",
                    ReleaseYear = 2025,
                    Rating = 5,
                    Description = "An online co-op horror game with up to 6 players. Locate valuable," +
                    " fully physics-based objects and handle them with care as you retrieve" +
                    " and extract to satisfy your creator's desires.",
                    ImageName = "game_placeholder.png",
                    IsInWishlist = false
                },
                new GameItem
                {
                    Title = "DELTARUNE",
                    Genre = "RPG",
                    Platform = "PC & Console",
                    ReleaseYear = 2025,
                    Rating = 5,
                    Description = "Dive into the parallel story to UNDERTALE! " +
                    "Fight or spare your way through action-packed battles as you" +
                    " explore a mysterious world alongside an endearing cast of new" +
                    " and familiar characters. Chapters 1-5 are available now," +
                    " with more planned as free updates!",
                    ImageName = "game_placeholder.png",
                    IsInWishlist = false
                },
                new GameItem
                {
                    Title = "Lobotomy Corporation | Monster Management Simulation",
                    Genre = "Simulation",
                    Platform = "PC",
                    ReleaseYear = 2018,
                    Rating = 4,
                    Description = "A roguelite monster-management simulation inspired" +
                    " by the likes of the SCP Foundation, Cabin in the Woods, and Warehouse 13." +
                    " Order your employees to perform work with the creatures and watch as it unfolds;" +
                    " harness greater energy, and expand the facility",
                    ImageName = "game_placeholder.png",
                    IsInWishlist = false
                },
                new GameItem
                {
                    Title = "Subnautica 2",
                    Genre = "Action",
                    Platform = "PC",
                    ReleaseYear = 2026,
                    Rating = 4,
                    Description = "Subnautica 2 is an underwater survival adventure set" +
                    " on an all-new alien world, developed by Unknown Worlds." +
                    " Play alone or with friends in 4-player co-op." +
                    " Adapt to survive by building custom bases and crafting tools." +
                    " Explore the unknown to uncover the mysteries hidden within the depths.",
                    ImageName = "game_placeholder.png",
                    IsInWishlist = false
                }
            ];
        }
    }
}
