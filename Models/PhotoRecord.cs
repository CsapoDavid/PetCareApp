using SQLite;

namespace BYV6V1_mobilprog_beadando_MP.Models;

public class PhotoRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string ImagePath { get; set; }

    public DateTime DateAdded { get; set; }
}