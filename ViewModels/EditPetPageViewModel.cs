using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BYV6V1_mobilprog_beadando_MP.Models;
using BYV6V1_mobilprog_beadando_MP.Services;
using System.IO;
using Microsoft.Maui.Media;

namespace BYV6V1_mobilprog_beadando_MP.ViewModels;

[QueryProperty(nameof(EditedPet), "Pet")]
public partial class EditPetPageViewModel : ObservableObject
{
    private readonly IPetDatabase _database;

    [ObservableProperty]
    Pet editedPet;

    [ObservableProperty]
    Pet draft;

    public EditPetPageViewModel(IPetDatabase database)
    {
        _database = database;
    }
    partial void OnEditedPetChanged(Pet value)
    {
        if (value != null)
        {
            Draft = value.GetCopy();
        }
    }

    [RelayCommand]
    public async Task SavePet()
    {
        if (string.IsNullOrWhiteSpace(Draft.Name))
        {
            await Shell.Current.DisplayAlert("Hiba", "A név megadása kötelező!", "OK");
            return;
        }
        if (!string.IsNullOrEmpty(ImagePath))
        {
            Draft.ProfileImagePath = ImagePath;
        }
        if (Draft.Id == 0)
        {
            await _database.CreatePetAsync(Draft);
        }
        else
        {
            await _database.UpdatePetAsync(Draft);

            if (EditedPet != null)
            {
                EditedPet.Name = Draft.Name;
                EditedPet.Species = Draft.Species;
                EditedPet.BirthDate = Draft.BirthDate;
                EditedPet.ProfileImagePath = Draft.ProfileImagePath;
            }
        }

        if (!string.IsNullOrEmpty(ImagePath))
        {
            var galleryPhoto = new PhotoRecord
            {
                ImagePath = ImagePath,
                DateAdded = DateTime.Now
            };

            await _database.SavePhotoAsync(galleryPhoto);
        }

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    public async Task CancelEdit()
    {
        await Shell.Current.GoToAsync("..");
    }
    private string _imagePath;
    public string ImagePath
    {
        get => _imagePath;
        set
        {
            _imagePath = value;
            OnPropertyChanged(nameof(ImagePath));
        }
    }

    [RelayCommand]
    private async Task TakePhotoAsync()
    {
        if (MediaPicker.Default.IsCaptureSupported)
        {
            var photo = await MediaPicker.Default.CapturePhotoAsync();
            if (photo != null)
            {
                string localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
                using Stream sourceStream = await photo.OpenReadAsync();
                using FileStream localFileStream = File.OpenWrite(localFilePath);
                await sourceStream.CopyToAsync(localFileStream);

                ImagePath = localFilePath;
            }
        }
    }
    [RelayCommand]
    private async Task PickPhotoAsync()
    {
        var photo = await MediaPicker.Default.PickPhotoAsync();
        if (photo != null)
        {
            ImagePath = photo.FullPath;
        }
    }
}