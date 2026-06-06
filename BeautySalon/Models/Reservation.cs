using System.ComponentModel.DataAnnotations;
using static BeautySalon.Helpers.ClassHelpers;

namespace BeautySalon.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public DateTime ReservationDate { get; set; }

        public ReservationStatus Status { get; set; }

        public string Notes { get; set; }

        public string UserId { get; set; }

        public decimal ServicePrice { get; set; }

        public AppUser User { get; set; }

        public int ServiceId { get; set; }

        public Service Service { get; set; }
    }
}
