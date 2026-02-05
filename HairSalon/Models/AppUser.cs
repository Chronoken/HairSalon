using Microsoft.AspNetCore.Identity;

namespace HairSalon.Models
{
    public class AppUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public List<Reservation>? Reservations { get; set; }
    }
}
