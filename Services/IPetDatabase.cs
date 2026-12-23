using BYV6V1_mobilprog_beadando_MP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BYV6V1_mobilprog_beadando_MP.Services

{
    public interface IPetDatabase
    {
        Task<List<Pet>> GetPetsAsync();
        Task<List<Pet>> GetPetsBySpeciesAsync(string species);
        Task<int> CreatePetAsync(Pet item);
        Task<int> UpdatePetAsync(Pet item);
        Task<int> DeletePetAsync(Pet item);
        Task<List<PhotoRecord>> GetPhotosAsync();
        Task<int> SavePhotoAsync(PhotoRecord photo);
        Task<int> DeletePhotoAsync(PhotoRecord photo);
        Task<List<CalendarEvent>> GetEventsAsync();
        Task<int> SaveEventAsync(CalendarEvent calendarEvent);
        Task<int> DeleteEventAsync(CalendarEvent calendarEvent);
    }
}
