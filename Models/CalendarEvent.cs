using SQLite;
namespace BYV6V1_mobilprog_beadando_MP.Models;

public class CalendarEvent
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string EventType { get; set; } = "Orvos";
    public string Icon { get; set; } = "🩺";
}