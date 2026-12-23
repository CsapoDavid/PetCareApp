using BYV6V1_mobilprog_beadando_MP.Models;
using BYV6V1_mobilprog_beadando_MP.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BYV6V1_mobilprog_beadando_MP.ViewModels;

[QueryProperty(nameof(Photo), "Photo")]
public partial class PhotoDetailsViewModel : ObservableObject
{
    private readonly IPetDatabase _database;

    [ObservableProperty]
    private PhotoRecord photo;

    public PhotoDetailsViewModel(IPetDatabase database)
    {
        _database = database;
    }

    [RelayCommand]
    public async Task SharePhotoAsync()
    {
        if (File.Exists(Photo.ImagePath))
        {
            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Kép megosztása",
                File = new ShareFile(Photo.ImagePath)
            });
        }
    }

    [RelayCommand]
    public async Task DeletePhotoAsync()
    {
        bool answer = await Shell.Current.DisplayAlert("Törlés", "Biztosan törlöd ezt a képet?", "Igen", "Nem");
        if (answer)
        {
            await _database.DeletePhotoAsync(Photo);
            await Shell.Current.GoToAsync("..");
        }
    }
}