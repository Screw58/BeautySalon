using BeautySalon.Models;

namespace BeautySalon.ViewModels
{
    public class AdminCalendarViewModel
    {
        public DateTime WeekStart { get; set; }

        public DateTime WeekEnd { get; set; }

        public List<Reservation> Reservations { get; set; }
    }
}
