using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.Controls.PlatformConfiguration;
using System.Collections.ObjectModel;
using BYV6V1_mobilprog_beadando_MP.Services;
using BYV6V1_mobilprog_beadando_MP.Models;

namespace BYV6V1_mobilprog_beadando_MP;

public partial class MainPageViewModel : ObservableObject
{
    private IPetDatabase database;
    public ObservableCollection<Pet> Pets { get; set; }

    [ObservableProperty]
    Pet selectedPet;
    public MainPageViewModel(IPetDatabase db)
    {
        database = db;
        Pets = new ObservableCollection<Pet>();
    }
    public async Task InitializeAsync()
    {
        var petList = await database.GetPetsAsync();
        Pets.Clear();
        petList.ForEach(Pets.Add);
    }

    [RelayCommand]
    public async Task ShowPetDetailsAsync(Pet tappedPet)
    {
        if (tappedPet != null)
        {
            SelectedPet = tappedPet;
            var param = new ShellNavigationQueryParameters
        {
            { "Pet", tappedPet }
        };
            await Shell.Current.GoToAsync("petdetails", param);
        }
    }

    [RelayCommand]
    public async Task NewPetAsync()
    {
        SelectedPet = null;
        var param = new ShellNavigationQueryParameters
        {
             { "Pet", new Pet(){BirthDate = DateTime.Today} }
        };
        await Shell.Current.GoToAsync("editpet", param);
    }
}