using BYV6V1_mobilprog_beadando_MP.ViewModels;
using BYV6V1_mobilprog_beadando_MP.Services;

namespace BYV6V1_mobilprog_beadando_MP.Views;

public partial class MainPage : ContentPage
{
    private MainPageViewModel _viewModel;
    private readonly IPetDatabase _database;

    public MainPage(MainPageViewModel viewModel, IPetDatabase database)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _database = database;
        BindingContext = viewModel;
    }

    private static bool _isMedicalAlertShown = false;
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
        if (!_isMedicalAlertShown)
        {
            if (_database != null)
            {
                var events = await _database.GetEventsAsync();
                var upcoming = events.Where(e => e.EventDate.Date == DateTime.Today || e.EventDate.Date == DateTime.Today.AddDays(1)).ToList();

                foreach (var ev in upcoming)
                {
                    await Shell.Current.DisplayAlert("⏰ Kisállatnapló Emlékeztető", $"Közelgő esemény: {ev.Title} ({ev.EventDate:yyyy.MM.dd})", "Rendben");
                }
                _isMedicalAlertShown = true;
            }
        }
        
    }
}