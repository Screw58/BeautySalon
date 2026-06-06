using System.ComponentModel.DataAnnotations;

namespace BeautySalon.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nazwa usługi")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Opis")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Cena")]
        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }

        public string ImageUrl { get; set; }

        public bool IsActive { get; set; }


        public ICollection<Reservation> Reservations { get; set; }
    }
}
