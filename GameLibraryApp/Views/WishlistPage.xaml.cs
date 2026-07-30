using GameLibraryApp.Services;

namespace GameLibraryApp.Views;

public partial class WishlistPage : ContentPage
{
    public WishlistPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            WishlistView.ItemsSource =
                await GameDataService.Instance.GetWishlistGamesAsync();
        }
        catch (Exception exception)
        {
            await DisplayAlert(
                "Database error",
                $"The wishlist could not be loaded. {exception.Message}",
                "OK");
        }
    }
}
