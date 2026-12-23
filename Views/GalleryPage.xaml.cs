using BYV6V1_mobilprog_beadando_MP.Models;
using BYV6V1_mobilprog_beadando_MP.ViewModels;
namespace BYV6V1_mobilprog_beadando_MP.Views;

public partial class GalleryPage : ContentPage
{
    private GalleryViewModel _viewModel;
    public GalleryPage(GalleryViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadPhotosAsync();
    }

    private async void OnCameraClicked(object sender, EventArgs e)
    {
        await _viewModel.AddPhotoFromCameraAsync();
    }

    private async void OnGalleryClicked(object sender, EventArgs e)
    {
        await _viewModel.AddPhotoFromGalleryAsync();
    }

    private async void OnPhotoSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is PhotoRecord selectedPhoto)
        {
            var navigationParameter = new Dictionary<string, object>
        {
            { "Photo", selectedPhoto }
        };
            await Shell.Current.GoToAsync(nameof(PhotoDetailsPage), navigationParameter);
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}