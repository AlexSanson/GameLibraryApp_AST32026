using GameLibraryApp.Services;

namespace GameLibraryApp.Views
{
    public partial class GamesPage : ContentPage
    {
        public GamesPage()
        {
            InitializeComponent();

            var gameDataService = new GameDataService();
            GamesCollectionView.ItemsSource = gameDataService.GetGames();
        }
    }
}
