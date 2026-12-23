using Microsoft.Extensions.Logging;
using BYV6V1_mobilprog_beadando_MP.Services;
using BYV6V1_mobilprog_beadando_MP.ViewModels;
using BYV6V1_mobilprog_beadando_MP.Views;

namespace BYV6V1_mobilprog_beadando_MP
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<IPetDatabase, SQLitePetDatabase>();
            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<EditPetPageViewModel>();
            builder.Services.AddTransient<EditPetPage>();
            builder.Services.AddTransient<PetDetailsViewModel>();
            builder.Services.AddTransient<PetDetailsPage>();
            builder.Services.AddSingleton<GalleryViewModel>();
            builder.Services.AddSingleton<GalleryPage>();
            builder.Services.AddTransient<CalendarViewModel>();
            builder.Services.AddTransient<CalendarPage>();
            builder.Services.AddTransient<ViewModels.PhotoDetailsViewModel>();
            builder.Services.AddTransient<Views.PhotoDetailsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}