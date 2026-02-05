using System.ComponentModel.DataAnnotations;

namespace HairSalon.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        
        [Display(Name = "Data i godzina rezerwacji")]
        [DataType(DataType.DateTime)]
        public DateTime ReservationDate { get; set; }
        
        public string UserId { get; set; } = null!;
        public AppUser? User { get; set; }
        
        [Display(Name = "Usluga")]
        public int ServiceId { get; set; }
        public Service? Service { get; set; }
        
        public string Status { get; set; } = "Pending";
        
        [Display(Name = "Notatki")]
        public string? Notes { get; set; }
        
        public DateTime CreatedDate { get; set; }
    }
}
