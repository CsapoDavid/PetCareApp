using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BYV6V1_mobilprog_beadando_MP.Models;
using BYV6V1_mobilprog_beadando_MP.Services;
using System.Collections.ObjectModel;

namespace BYV6V1_mobilprog_beadando_MP.ViewModels;

public partial class CalendarViewModel : ObservableObject
{
    private readonly IPetDatabase _database;

    [ObservableProperty]
    ObservableCollection<CalendarEvent> upcomingEvents;

    [ObservableProperty]
    bool isAddingEvent = false;

    [ObservableProperty]
    bool isNotAddingEvent = true;

    [ObservableProperty]
    string newEventTitle;

    [ObservableProperty]
    DateTime newEventDate = DateTime.Today;

    public CalendarViewModel(IPetDatabase database)
    {
        _database = database;
        UpcomingEvents = new ObservableCollection<CalendarEvent>();
    }

    public async Task LoadEventsAsync()
    {
        UpcomingEvents.Clear();
        var allEvents = new List<CalendarEvent>();
        var dbEvents = await _database.GetEventsAsync();
        foreach (var dbEvent in dbEvents)
        {
            if (dbEvent.EventDate.Date < DateTime.Now.Date)
            {
                await _database.DeleteEventAsync(dbEvent);
            }
            else
            {
                allEvents.Add(dbEvent);
            }
        }
        var pets = await _database.GetPetsAsync();
        int currentYear = DateTime.Now.Year;
        foreach (var pet in pets)
        {
            if (pet.BirthDate != default)
            {
                DateTime thisYearsBirthday = new DateTime(currentYear, pet.BirthDate.Month, pet.BirthDate.Day);
                if (thisYearsBirthday < DateTime.Now.Date)
                    thisYearsBirthday = thisYearsBirthday.AddYears(1);

                allEvents.Add(new CalendarEvent
                {
                    Title = $"{pet.Name} születésnapja!",
                    EventDate = thisYearsBirthday,
                    EventType = "Születésnap",
                    Icon = "🎂"
                });
            }
        }
        var sortedEvents = allEvents.OrderBy(e => e.EventDate).ToList();
        foreach (var e in sortedEvents)
            UpcomingEvents.Add(e);
    }

    [RelayCommand]
    public void ShowAddEvent()
    {
        IsAddingEvent = true;
        IsNotAddingEvent = false;
        NewEventTitle = string.Empty;
        NewEventDate = DateTime.Today;
    }

    [RelayCommand]
    public void CancelAddEvent()
    {
        IsAddingEvent = false;
        IsNotAddingEvent = true;
    }

    [RelayCommand]
    public async Task SaveNewEventAsync()
    {
        if (string.IsNullOrWhiteSpace(NewEventTitle))
        {
            await Shell.Current.DisplayAlert("Hiba", "Kérlek, add meg az esemény nevét!", "OK");
            return;
        }
        var newEvent = new CalendarEvent
        {
            Title = NewEventTitle,
            EventDate = NewEventDate,
            EventType = "Orvos",
            Icon = "🩺"
        };
        await _database.SaveEventAsync(newEvent);
        IsAddingEvent = false;
        IsNotAddingEvent = true;
        await LoadEventsAsync();
    }

    [RelayCommand]
    public async Task DeleteEventAsync(CalendarEvent ev)
    {
        if (ev == null || ev.Id == 0)
        {
            await Shell.Current.DisplayAlert("Hiba", "Az automatikus szülinapokat nem törölheted!", "OK");
            return;
        }

        bool answer = await Shell.Current.DisplayAlert("Törlés", $"Biztosan törlöd ezt: {ev.Title}?", "Igen", "Mégse");
        if (answer)
        {
            await _database.DeleteEventAsync(ev);
            await LoadEventsAsync();
        }
    }
}