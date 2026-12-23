using BYV6V1_mobilprog_beadando_MP.Views;

namespace BYV6V1_mobilprog_beadando_MP
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("editpet", typeof(EditPetPage));
            Routing.RegisterRoute("petdetails", typeof(PetDetailsPage));
            Routing.RegisterRoute(nameof(Views.PhotoDetailsPage), typeof(Views.PhotoDetailsPage));
        }
    }
}
