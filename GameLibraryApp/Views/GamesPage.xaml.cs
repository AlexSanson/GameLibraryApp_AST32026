using GameLibraryApp.Models;
using GameLibraryApp.Services;

namespace GameLibraryApp.Views
{
    public partial class GamesPage : ContentPage
    {
        private const string AllGenres = "All Genres";
        private List<GameItem> games = [];

        public GamesPage()
        {
            InitializeComponent();

            GamesSearchBar.TextChanged += OnSearchTextChanged;
            GenrePicker.SelectedIndexChanged += OnGenreSelectedIndexChanged;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                games = await GameDataService.Instance.GetGamesAsync();
                ApplyFilters();
            }
            catch (Exception exception)
            {
                await DisplayAlert(
                    "Database error",
                    $"The games could not be loaded. {exception.Message}",
                    "OK");
            }
        }

        private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OnGenreSelectedIndexChanged(object? sender, EventArgs e)
        {
            ApplyFilters();
        }

        private async void OnAddToWishlistClicked(object? sender, EventArgs e)
        {
            if (sender is not Button { CommandParameter: GameItem selectedGame })
            {
                return;
            }

            await GameDataService.Instance.SetWishlistStatusAsync(
                selectedGame,
                true);

            await DisplayAlert(
                "Wishlist updated",
                $"{selectedGame.Title} has been added to your wishlist.",
                "OK");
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
