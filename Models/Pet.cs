using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;

namespace BYV6V1_mobilprog_beadando_MP.Models
{
    public partial class Pet : ObservableObject
    {
        [ObservableProperty]
        [property: PrimaryKey]
        [property: AutoIncrement]
        int id;

        [ObservableProperty]
        string name;

        [ObservableProperty]
        string species;

        [ObservableProperty]
        DateTime birthDate;

        [ObservableProperty]
        string profileImagePath = "dotnet_bot.png";

        public Pet GetCopy()
        {
            return (Pet)this.MemberwiseClone();
        }
        [Ignore]
        public string AgeDisplay
        {
            get
            {
                var today = DateTime.Today;
                int age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;

                if (age == 0)
                {
                    int months = (today.Year - BirthDate.Year) * 12 + today.Month - BirthDate.Month;
                    return $"{Math.Max(0, months)} hónapos";
                }
                return $"{age} éves";
            }
        }
    }
}
