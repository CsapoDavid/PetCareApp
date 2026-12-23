using BYV6V1_mobilprog_beadando_MP.ViewModels;
namespace BYV6V1_mobilprog_beadando_MP.Views;

public partial class PetDetailsPage : ContentPage
{
    public PetDetailsPage(PetDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}