using GameLibraryApp.Models;
using GameLibraryApp.Services;

namespace GameLibraryApp.Views
{
    public partial class GamesPage : ContentPage
    {
        private const string AllGenres = "All Genres";
        private readonly List<GameItem> games;

        public GamesPage()
        {
            InitializeComponent();

            var gameDataService = new GameDataService();
            games = gameDataService.GetGames();

            GamesSearchBar.TextChanged += OnSearchTextChanged;
            GenrePicker.SelectedIndexChanged += OnGenreSelectedIndexChanged;

            ApplyFilters();
        }

        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OnGenreSelectedIndexChanged(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var searchText = GamesSearchBar.Text?.Trim() ?? string.Empty;
            var selectedGenre = GenrePicker.SelectedItem as string ?? AllGenres;

            var filteredGames = games
                .Where(game =>
                    (string.IsNullOrEmpty(searchText) ||
                     game.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase)) &&
                    (selectedGenre == AllGenres ||
                     game.Genre.Equals(selectedGenre, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            GamesView.ItemsSource = filteredGames;
            ResultCountLabel.Text =
                $"{filteredGames.Count} game{(filteredGames.Count == 1 ? string.Empty : "s")} found";
        }
    }
}
