using BYV6V1_mobilprog_beadando_MP.ViewModels;
namespace BYV6V1_mobilprog_beadando_MP.Views;

public partial class EditPetPage : ContentPage
{
    public EditPetPage(EditPetPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}