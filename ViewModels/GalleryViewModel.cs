using BYV6V1_mobilprog_beadando_MP.Models;
using BYV6V1_mobilprog_beadando_MP.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace BYV6V1_mobilprog_beadando_MP.ViewModels;

public partial class GalleryViewModel : ObservableObject
{
    private readonly IPetDatabase _database;

    [ObservableProperty]
    ObservableCollection<PhotoRecord> photos;


    public GalleryViewModel(IPetDatabase database)
    {
        _database = database;
        Photos = new ObservableCollection<PhotoRecord>();
    }

    public async Task LoadPhotosAsync()
    {
        var list = await _database.GetPhotosAsync();
        Photos.Clear();
        foreach (var p in list) Photos.Add(p);
    }

    [RelayCommand]
    public async Task AddPhotoFromCameraAsync()
    {
        if (MediaPicker.Default.IsCaptureSupported)
        {
            var photo = await MediaPicker.Default.CapturePhotoAsync();
            await SaveAndLoadPhotoAsync(photo);
        }
    }

    [RelayCommand]
    public async Task AddPhotoFromGalleryAsync()
    {
        var photo = await MediaPicker.Default.PickPhotoAsync();
        await SaveAndLoadPhotoAsync(photo);
    }

    private async Task SaveAndLoadPhotoAsync(FileResult photo)
    {
        if (photo != null)
        {
            var localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
            using Stream sourceStream = await photo.OpenReadAsync();
            using FileStream localFileStream = File.OpenWrite(localFilePath);
            await sourceStream.CopyToAsync(localFileStream);

            var newRecord = new PhotoRecord
            {
                ImagePath = localFilePath,
                DateAdded = DateTime.Now,
            };

            await _database.SavePhotoAsync(newRecord);
            await LoadPhotosAsync();
        }
    }
}