using System.ComponentModel.DataAnnotations;

namespace HairSalon.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Display(Name = "Nazwa uslugi")]
        public string Name { get; set; } = null!;

        [Display(Name = "Opis")]
        public string Description { get; set; } = null!;

        [Display(Name = "Cena (PLN)")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Display(Name = "Czas trwania (min)")]
        public int DurationMinutes { get; set; }

        public List<Reservation>? Reservations { get; set; }
    }
}
