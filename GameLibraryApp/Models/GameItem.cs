using SQLite;
namespace GameLibraryApp.Models
{
    [Table("Games")]
    public class GameItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public string Platform { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        public double Rating { get; set; }

        public string Description { get; set; } = string.Empty;

        public string ImageName { get; set; } = string.Empty;

        public bool IsInWishlist { get; set; }
    }
}
