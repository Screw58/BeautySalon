using BeautySalon.Models;

namespace BeautySalon.ViewModels
{
    public class AdminReservationsViewModel
    {
        public List<Reservation> Reservations { get; set; }

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }
    }
}
