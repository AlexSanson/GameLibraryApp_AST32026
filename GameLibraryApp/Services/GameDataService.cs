using GameLibraryApp.Models;

namespace GameLibraryApp.Services
{
    public class GameDataService
    {
        public List<GameItem> GetGames()
        {
            return new List<GameItem>
            {
                new GameItem
                {
                    Id = 1,
                    Title = "",
                    Genre = "",
                    Platform = "",
                    ReleaseYear = 0,
                    Rating = 0,
                    Description = "",
                    ImageName = "",
                    IsInWishlist = false
                },
                new GameItem
                {
                    
                },
                new GameItem
                {
                    
                }
            };
        }
    }
}
