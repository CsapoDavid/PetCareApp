using BYV6V1_mobilprog_beadando_MP.ViewModels;

namespace BYV6V1_mobilprog_beadando_MP.Views;

public partial class CalendarPage : ContentPage
{
    private CalendarViewModel _viewModel;

    public CalendarPage(CalendarViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadEventsAsync();
    }
}