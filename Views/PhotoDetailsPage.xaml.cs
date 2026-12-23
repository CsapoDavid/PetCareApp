using BYV6V1_mobilprog_beadando_MP.ViewModels;

namespace BYV6V1_mobilprog_beadando_MP.Views;

public partial class PhotoDetailsPage : ContentPage
{
    public PhotoDetailsPage(PhotoDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}