using BYV6V1_mobilprog_beadando_MP.Models;
using SQLite;

namespace BYV6V1_mobilprog_beadando_MP.Services;

public class SQLitePetDatabase : IPetDatabase
{
    private SQLiteAsyncConnection _database;

    async Task Init()
    {
        if (_database != null) return;
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "Pets.db3");
        _database = new SQLiteAsyncConnection(dbPath);

        await _database.CreateTableAsync<Pet>();
        await _database.CreateTableAsync<PhotoRecord>();
        await _database.CreateTableAsync<Pet>();
        await _database.CreateTableAsync<PhotoRecord>();
        await _database.CreateTableAsync<CalendarEvent>();
    }
    public async Task<int> CreatePetAsync(Pet item) { await Init(); return await _database.InsertAsync(item); }
    public async Task<int> DeletePetAsync(Pet item) { await Init(); return await _database.DeleteAsync(item); }
    public async Task<List<Pet>> GetPetsAsync() { await Init(); return await _database.Table<Pet>().ToListAsync(); }
    public async Task<int> UpdatePetAsync(Pet item) { await Init(); return await _database.UpdateAsync(item); }
    public async Task<List<Pet>> GetPetsBySpeciesAsync(string species)
    {
        await Init();
        return await _database.Table<Pet>().Where(p => p.Species.ToLower() == species.ToLower()).ToListAsync();
    }
    public async Task<List<PhotoRecord>> GetPhotosAsync()
    {
        await Init();
        return await _database.Table<PhotoRecord>().OrderByDescending(p => p.DateAdded).ToListAsync();
    }
    public async Task<int> SavePhotoAsync(PhotoRecord photo)
    {
        await Init();
        if (photo.Id != 0)
            return await _database.UpdateAsync(photo);
        else
            return await _database.InsertAsync(photo);
    }
    public async Task<int> DeletePhotoAsync(PhotoRecord photo)
    {
        await Init();
        return await _database.DeleteAsync(photo);
    }
    public async Task<List<CalendarEvent>> GetEventsAsync()
    {
        await Init();
        return await _database.Table<CalendarEvent>().ToListAsync();
    }

    public async Task<int> SaveEventAsync(CalendarEvent calendarEvent)
    {
        await Init();
        if (calendarEvent.Id != 0)
            return await _database.UpdateAsync(calendarEvent);
        else
            return await _database.InsertAsync(calendarEvent);
    }
    public async Task<int> DeleteEventAsync(CalendarEvent calendarEvent)
    {
        await Init();
        return await _database.DeleteAsync(calendarEvent);
    }
}