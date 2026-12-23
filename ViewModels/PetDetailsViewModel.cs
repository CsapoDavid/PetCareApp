using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BYV6V1_mobilprog_beadando_MP.Services;
using BYV6V1_mobilprog_beadando_MP.Models;
using System.IO;
using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace BYV6V1_mobilprog_beadando_MP.ViewModels
{
    [QueryProperty(nameof(Pet), "Pet")]
    public partial class PetDetailsViewModel : ObservableObject
    {
        private readonly IPetDatabase _database;

        [ObservableProperty]
        Pet pet;

        public PetDetailsViewModel(IPetDatabase database)
        {
            _database = database;
        }
        [RelayCommand]
        public async Task TakePhotoAsync()
        {
            if (MediaPicker.Default.IsCaptureSupported)
            {
                var photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo != null)
                {
                    var localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
                    using Stream sourceStream = await photo.OpenReadAsync();
                    using FileStream localFileStream = File.OpenWrite(localFilePath);
                    await sourceStream.CopyToAsync(localFileStream);
                    var galleryPhoto = new PhotoRecord
                    {
                        ImagePath = localFilePath,
                        DateAdded = DateTime.Now,
                    };
                    await _database.SavePhotoAsync(galleryPhoto);
                    Pet.ProfileImagePath = localFilePath;
                    await _database.UpdatePetAsync(Pet);
                    OnPropertyChanged(nameof(Pet));
                }
            }
        }

        [RelayCommand]
        public async Task PickPhotoAsync()
        {
            var photo = await MediaPicker.Default.PickPhotoAsync();

            if (photo != null)
            {
                var localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
                using Stream sourceStream = await photo.OpenReadAsync();
                using FileStream localFileStream = File.OpenWrite(localFilePath);
                await sourceStream.CopyToAsync(localFileStream);
                var galleryPhoto = new PhotoRecord
                {
                    ImagePath = localFilePath,
                    DateAdded = DateTime.Now,
                };
                await _database.SavePhotoAsync(galleryPhoto);
                Pet.ProfileImagePath = localFilePath;
                await _database.UpdatePetAsync(Pet);
                OnPropertyChanged(nameof(Pet));
            }
        }

        [RelayCommand]
        public async Task SharePetInfoAsync()
        {
            string shareText = $"Kisállatom adatai:\nNév: {Pet.Name}\nFajta: {Pet.Species}\nKor: {Pet.AgeDisplay}";

            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Title = "Kisállat adatai",
                Text = shareText
            });
        }

        [RelayCommand]
        public async Task EditPetAsync()
        {
            if (Pet != null)
            {
                var param = new ShellNavigationQueryParameters { { "Pet", Pet } };
                await Shell.Current.GoToAsync("editpet", param);
            }
        }

        [RelayCommand]
        public async Task DeletePetAsync()
        {
            if (Pet != null)
            {
                bool answer = await Shell.Current.DisplayAlert("Törlés", $"Biztosan törölni szeretnéd {Pet.Name}-t?", "Igen", "Mégse");
                if (answer)
                {
                    await _database.DeletePetAsync(Pet);
                    await Shell.Current.GoToAsync("..");
                }
            }
        }
    }
}
