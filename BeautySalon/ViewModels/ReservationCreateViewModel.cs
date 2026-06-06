using System.ComponentModel.DataAnnotations;

namespace BeautySalon.ViewModels
{
    public class ReservationCreateViewModel
    {
        public int ServiceId { get; set; }

        public string? ServiceName { get; set; }

        public string? ServiceDescription { get; set; }

        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }

        public string? ImageUrl { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string Time { get; set; }
    }
}
