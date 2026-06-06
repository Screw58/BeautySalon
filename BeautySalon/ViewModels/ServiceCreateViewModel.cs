using System.ComponentModel.DataAnnotations;

namespace BeautySalon.ViewModels
{
    public class ServiceCreateViewModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public int DurationMinutes { get; set; }

        public IFormFile Image { get; set; }
    }
}
