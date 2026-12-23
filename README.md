# PetCareApp

A cross-platform mobile application for managing pet profiles, tracking important events, and organizing pet photos.

**PetCareApp** was developed independently as a university project using C# and .NET MAUI.

## Screenshots

| Home | Calendar |
|:---:|:---:|
| ![Home screen](screenshots/01-home.png) | ![Calendar screen](screenshots/02-calendar.png) |
| **Gallery** | **Edit Pet** |
| ![Gallery screen](screenshots/03-gallery.png) | ![Edit pet screen](screenshots/04-edit-pet.png) |

## Features

- **Pet management** – Add and manage pet profiles, including their details and profile pictures.
- **Pet details** – View information about individual pets.
- **Calendar** – Add and delete upcoming events.
- **Birthday tracking** – Automatically display pets' birthdays in the calendar.
- **Photo gallery** – Capture photos using the device camera or select existing images from the device gallery.
- **Local data storage** – Store pet profiles, photos, and calendar events in a local SQLite database.

## Technologies

- C#
- .NET 9
- .NET MAUI
- XAML
- MVVM architecture
- CommunityToolkit.Mvvm
- SQLite (`sqlite-net-pcl`)

## Project Structure

The application follows the MVVM architectural pattern.

- **Models** – Data models for pets, photos, and calendar events.
- **Views** – XAML-based user interface pages.
- **ViewModels** – Presentation logic and data binding.
- **Services** – Database access and data management.
- **Platforms** – Platform-specific configuration and implementation.
- **Resources** – Application icons, images, fonts, and styles.

## Getting Started

### Requirements

- Visual Studio 2022 with .NET MAUI support
- .NET 9 SDK
- .NET MAUI workload
- Android emulator or a compatible device (for Android deployment)

### Running the application

1. Clone the repository:

   ```bash
   git clone https://github.com/CsapoDavid/PetCareApp.git
   ```

2. Open the `.csproj` file in Visual Studio.

3. Restore the NuGet packages.

4. Select an available target platform and run the application.

## Notes

This project was created for educational purposes as an individual university project.